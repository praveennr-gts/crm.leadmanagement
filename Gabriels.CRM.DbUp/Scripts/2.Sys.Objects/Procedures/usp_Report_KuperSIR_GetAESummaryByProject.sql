SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_KuperSIR_GetAESummaryByProject] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	----------------------------------------------------------------------------
	---Split the AgentId Values
	----------------------------------------------------------------------------
	CREATE TABLE #AgentId (
		IdAEProject INT
		,IdAgents VARCHAR(100)
		)

	INSERT INTO #AgentId
	SELECT IdAEProject = A.IdAEProject
		,IdAgents = b.value
	FROM [Log_KuperSIR_AEProject] a WITH (NOLOCK)
	CROSS APPLY dbo.Split(IdAgents, ',') b
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND ISNULL(a.Active, 'Y') = 'Y'

	--select * from #AgentId
	------------------------------------------------------------------------------
	--- DISTINCT AGENT COUNT
	------------------------------------------------------------------------------
	CREATE TABLE #TEMP (
		IdAEProject INT
		,[Distinct Agent Count] INT
		)

	INSERT INTO #TEMP
	SELECT IdAEProject
		,idagents = count(DISTINCT [Idagents])
	FROM #AgentId
	GROUP BY IdAEProject

	-----------------------------------------------------------------------------------------------
	----- GET THE PROJECT WISE DATA
	-----------------------------------------------------------------------------------------------
	CREATE TABLE #ProjectSummary (
		[IdAEProject] INT
		,[Project Name] VARCHAR(100)
		,[Total Interaction] VARCHAR(100)
		,[Total Duration] VARCHAR(100)
		,[Average Rating] DECIMAL(10, 2)
		)

	INSERT INTO #ProjectSummary (
		[IdAEProject]
		,[Project Name]
		,[Total Interaction]
		,[Total Duration]
		,[Average Rating]
		)
	SELECT a.[IdAEProject]
		,[Project Name] = B.GroupName + ' - ' + B.Name
		,[Total Interaction] = COUNT(InteractionVia)
		,[Total Duration] = REPLACE(CAST(CONVERT(VARCHAR, SUM(CAST([TimeSpent] AS MONEY)), 1) AS VARCHAR), '.00', '')
		,[Average Rating] = AVG(CAST(Rating AS NUMERIC(12, 2)))
	FROM [Log_KuperSIR_AEProject] A WITH (NOLOCK)
	INNER JOIN [Configuration_KuperSIR_AEProject] B WITH (NOLOCK) ON A.IdAEProject = B.IdAEProject
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND ISNULL(a.Active, 'Y') = 'Y'
	GROUP BY B.GroupName + ' - ' + B.Name
		,a.[IdAEProject]

	--------------------------------------------------------------------------------------------------------
	---GET OVERALL DATA
	---------------------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP1 (
		[IdAEProject] INT
		,[Project Name] VARCHAR(100)
		,[Total Interaction] VARCHAR(100)
		,[Total Duration] VARCHAR(100)
		,[Average Rating] DECIMAL(10, 2)
		,[Distinct Agent Count] INT
		)

	INSERT INTO #TEMP1
	SELECT a.[IdAEProject]
		,a.[Project Name]
		,a.[Total Interaction]
		,a.[Total Duration]
		,a.[Average Rating]
		,b.[Distinct Agent Count]
	FROM #ProjectSummary a
	INNER JOIN #TEMP b ON a.IdAEProject = b.IdAEProject
	ORDER BY [Total Interaction] DESC

	----------------------------------------------------------------------------------------------
	-- Return Showing ProjectSummary
	----------------------------------------------------------------------------------------------
	SELECT [Project Name]
		,[Total Interaction]
		,CAST([Total Duration] AS VARCHAR) + ' ' + 'mins' AS [Total Duration]
		,[Distinct Agent Count] AS [Total Distinct Agents]
		,[Average Rating]
	FROM #TEMP1
	ORDER BY CAST([Total Interaction] AS INT) DESC
END
GO

GRANT EXEC
	ON [usp_Report_KuperSIR_GetAESummaryByProject]
	TO CRM