SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetAgentLeads] --10,948,'','2018-09-01','2018-09-20'
	@IdAccountgroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME,
	@IdAgent NVARCHARTVP READONLY
AS
BEGIN


	CREATE TABLE #TEMP([Agent Name] VARCHAR(500), [Number Of Leads] INT, Category VARCHAR(500), [Status] VARCHAR(500))


		DECLARE @AgentFlag BIT = 0
		
	IF EXISTS(SELECT TOP 1 1 FROM @IdAgent)
	SET @AgentFlag = 1
	
	
	INSERT INTO #TEMP
	SELECT DISTINCT LTRIM(RTRIM(Agentnamefirst+' '+Agentnamelast)), COUNT(a.Category), ISNULL(a.Category,''), ISNULL(c.[Name],a.[Status]) 
	FROM Lead_ReferralInfo a
	INNER JOIN Cache_Agent b
	ON LTRIM(RTRIM(a.BrokerContact)) = LTRIM(RTRIM(b.Agentnamefirst+' '+b.Agentnamelast)) AND b.IdWebsite = 258
	LEFT JOIN Lead_ReferralStatuses c
	on a.[Status] = CAST(c.IdStatus as VARCHAR)
	LEFT JOIN @IdAgent T ON T.Value = b.IdAgent
	WHERE(@AgentFlag = 0 OR T.Value IS NOT NULL)
	AND CONVERT(VARCHAR(10),a.[Date],121) >= CONVERT(VARCHAR(10),@StartDate,121)
	AND CONVERT(VARCHAR(10),a.[Date],121) <= CONVERT(VARCHAR(10),@EndDate,121)
	AND a.Active = 1
	GROUP BY LTRIM(RTRIM(Agentnamefirst+' '+Agentnamelast)),ISNULL(a.Category,''), ISNULL(c.[Name],a.[Status]) 
	
	UPDATE #TEMP SET Category = '' WHERE Category = '0'

	UPDATE #TEMP SET [Status] = '' WHERE [Status] = '0'
	
	SELECT
		[Agent Name],
		[Number Of Leads],
		Category,
		[Status]
	FROM #TEMP
	
		
END	
GO

GRANT EXEC ON usp_Report_GetAgentLeads
TO CRM