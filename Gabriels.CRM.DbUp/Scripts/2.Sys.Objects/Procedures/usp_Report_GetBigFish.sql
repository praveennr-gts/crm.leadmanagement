SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetBigFish') IS NOT NULL
	DROP PROCEDURE usp_Report_GetBigFish
GO

CREATE PROCEDURE [dbo].[usp_Report_GetBigFish] --434,435,'','2017-01-01','2018-03-07'
	@IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	CREATE TABLE #BigFish (
		[Company Name] [VARCHAR](300)
		,[Agent Count] [VARCHAR](100)
		,[Date Last Activity] VARCHAR(MAX)
		,[Activity Type] VARCHAR(MAX)
		,[Note] VARCHAR(MAX)
		)

	----------------------------------------------------------------
	--- Get the Lead details and Extrainfo values
	----------------------------------------------------------------
	SELECT '<a target="_blank" href="http://gtscrm.gabriels.net/LeadDetail/' + CONVERT(VARCHAR(20), ISNULL(a.Idlead, '')) + '">' + ISNULL(b.FirstName,'')+' '+ISNULL(b.LastName,'') + '</a>' AS [Company Name]
		,DATEDIFF(DAY, a.DateLastActive, GETDATE()) AS LastActiveDaysElapsed
		,b.ExtraInfo
		,CONVERT(VARCHAR, a.DateLastActive, 101) AS [Date Last Activity]
		,e.[Description] AS [Activity Type]
		,c.[Comments] AS Note
	INTO #Temp
	FROM dbo.Lead a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.LeadActivity c WITH (NOLOCK) ON a.IdLead = c.IdLead
		AND a.DateLastActive = c.DateCreated
	INNER JOIN dbo.ActivityType e WITH (NOLOCK) ON c.ActivityType = e.ActivityType
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON b.IdAgent = d.IdAgent
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (
			b.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.DateLastActive >= @StartDate
		AND a.DateLastActive < @EndDate
		AND b.IdContactStatus <> - 10
		AND b.IdContactStatus < 1000
		AND NOT EXISTS (
			SELECT *
			FROM dbo.LeadActivity WITH (NOLOCK)
			WHERE IdLead = c.IdLead
				AND IdLeadActivity > c.IdLeadActivity
			)
		AND b.Active = 'Y'

	--------------------------------------------------------------------
	--- Parse the Extrainfo Values
	--------------------------------------------------------------------
	SELECT [Company Name]
		,LastActiveDaysElapsed
		,ExtraInfo
		,dbo.udf_CRM_GetExtraInfoKeyValue(ExtraInfo, 'Agents') AS [Agent Count]
		,[Date Last Activity]
		,[Activity Type]
		,Note
	INTO #Temp1
	FROM #Temp
	WHERE ISNUMERIC(dbo.udf_CRM_GetExtraInfoKeyValue(ExtraInfo, 'Agents')) = 1

	-----------------------------------------------------------------------
	--- Checking AgentCount AND Lease 3 Months
	------------------------------------------------------------------------ 
	INSERT INTO #BigFish
	SELECT [Company Name]
		,[Agent Count]
		,[Date Last Activity]
		,[Activity Type]
		,[Note]
	FROM #Temp1
	WHERE [Agent Count] > 200 --AND  DATEDIFF(DD,LastActiveDaysElapsed,GETDATE()) > 90
	ORDER BY [Company Name]

	-----------------------------------------------------------------------------
	--- Get the Results 
	------------------------------------------------------------------------------	
	SELECT [Company Name]
		,[Agent Count]
		,[Date Last Activity]
		,[Activity Type]
		,[Note]
	FROM #BigFish
END
GO

GRANT EXEC 
	ON [dbo].[usp_Report_GetBigFish]
	TO [crm]
