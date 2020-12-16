SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetAgentsConversionRate] --10,948,'','2016-01-01','2017-01-01'
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME,
	@IdAgent NVARCHARTVP READONLY
AS
BEGIN

	DECLARE @AgentFlag BIT = 0

	IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
	SET @AgentFlag = 1

	
	--CREATE TABLE #TEMP(Date DATETIME, AgentName VARCHAR(500), [Number Of Leads] INT, Closed DECIMAL(10,2), Leased DECIMAL(10,2))
	
	CREATE TABLE #TEMP([Agent Name] VARCHAR(500), Category VARCHAR(500), [Number Of Leads] INT, ClosedStatus INT , LeasedStatus INT,  PercentageOfClosed Decimal(20,3), PercentageOfLeased Decimal(20,3))
	
	INSERT INTO #TEMP([Agent Name],Category,[Number Of Leads],ClosedStatus,LeasedStatus)
	SELECT DISTINCT LTRIM(RTRIM(Agentnamefirst+' '+Agentnamelast)), ISNULL(a.Category,''),  COUNT(*), 
	SUM(CASE WHEN ([Status] = '1' OR [Status] = 'Closed')  THEN 1 ELSE 0 END),
	SUM(CASE WHEN ([Status] = '3' OR [Status] = 'Leased') THEN 1 ELSE 0 END) 
	FROM Lead_ReferralInfo a
	INNER JOIN Cache_Agent b
	ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst+' '+b.Agentnamelast)) AND b.IdWebsite = 258
	LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE  (@AgentFlag = 0 OR T.Value IS NOT NULL) 
	AND CONVERT(VARCHAR(10),a.[Date],121) >= CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.[Date],121) <= CONVERT(VARCHAR(10),@EndDate,121)
	AND a.Active = 1
	GROUP BY LTRIM(RTRIM(Agentnamefirst+' '+Agentnamelast)),ISNULL(a.Category,'')
	
	Update #TEMP SET PercentageOfClosed = cast(((CONVERT(decimal(20,3),ISNULL(ClosedStatus,0))*100)/[Number Of Leads]) as decimal(20,3))
	
	Update #TEMP SET PercentageOfLeased = cast(((CONVERT(decimal(20,3),ISNULL(LeasedStatus,0))*100)/[Number Of Leads]) as decimal(20,3))
	
	Update #TEMP SET Category = '' where Category = '0'

	
	
	SELECT 
		[Agent Name],
		Category,
		[Number Of Leads],
		CAST(PercentageOfClosed as VARCHAR)+'%' as Closed,
		CAST(PercentageOfLeased as VARCHAR)+'%' as Leased
	FROM #TEMP	
	
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentsConversionRate
	TO [crm]