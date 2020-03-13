SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetAgentActivitySummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetAgentActivitySummary
GO

CREATE PROCEDURE [dbo].[usp_Report_GetAgentActivitySummary] @IdAccountGroup INT
	,-- IdAgent is uniquely identified under each IdAccountGroup
	@IdAgent NVARCHAR(50) = NULL
	,@IdAccount INT = NULL
	,@IdTeam VARCHAR(200) = '1'
	,@IdContactStatus INT = 0
	,@TimeUnit INT = 0 -- 0 for DAY
	-- 1 for Week
	-- 2 for Month
	-- 10 for Current Week
	-- 20 for Current Month
	-- Special 100 for Today
AS
BEGIN
	IF @IdAgent IS NOT NULL
		SELECT @IdTeam = IdTeam
		FROM dbo.TeamAgentAssociation
		WHERE IdAgent = @IdAgent

	DECLARE @StartDate DATE
	DECLARE @EndDate DATE

	--Previous Day
	IF @TimeUnit = 0
	BEGIN
		SET @EndDate = GETDATE()
		SET @StartDate = DATEADD(DAY, - 1, @EndDate)
	END

	--Previous Week
	IF @TimeUnit = 1
	BEGIN
		SET @EndDate = DATEADD(DAY, 1 - DATEPART(DW, GETDATE()), GETDATE())
		SET @StartDate = DATEADD(WEEK, - 1, @EndDate)
	END

	--Previous Month
	IF @TimeUnit = 2
	BEGIN
		SET @EndDate = DATEADD(DAY, - (DAY(GETDATE()) - 1), GETDATE())
		SET @StartDate = DATEADD(MONTH, - 1, @EndDate)
	END

	--Current Week
	IF @TimeUnit = 10
	BEGIN
		SET @EndDate = DATEADD(DAY, 1, GETDATE())
		SET @StartDate = DATEADD(DAY, 1 - DATEPART(DW, GETDATE()), GETDATE())
	END

	--Current Month
	IF @TimeUnit = 20
	BEGIN
		SET @EndDate = DATEADD(DAY, 1, GETDATE())
		SET @StartDate = DATEADD(DAY, - (DAY(GETDATE()) - 1), GETDATE())
	END

	--Today
	IF @TimeUnit = 100
	BEGIN
		SET @EndDate = DATEADD(DAY, 1, GETDATE())
		SET @StartDate = DATEADD(DAY, - 1, @EndDate)
	END

	SELECT e.AgentNameFirst
		,d.Description
		,COUNT(*) AS ActivityCount
	FROM dbo.LeadActivity a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.Cache_Agent e ON a.IdAgent = e.IdAgent
	INNER JOIN dbo.ActivityType d ON a.ActivityType = d.ActivityType
	INNER JOIN dbo.TeamAgentAssociation t ON e.IdAgent = t.IdAgent
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND a.ActivityType NOT IN (
			1
			,40
			,1000
			,1010
			,1020
			)
		AND c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND t.IdTeam = @IdTeam
		AND (
			c.IdContactStatus = @IdContactStatus
			OR @IdContactStatus = 0
			)
	GROUP BY e.AgentNameFirst
		,d.Description
		,d.ActivityType
	ORDER BY e.AgentNameFirst
		,d.ActivityType

	SELECT e.AgentNameFirst
		,COUNT(DISTINCT a.IdLead) AS LeadCount
	FROM dbo.LeadActivity a
	INNER JOIN dbo.Lead b ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact c ON b.IdContact = c.IdContact
	INNER JOIN dbo.Cache_Agent e ON a.IdAgent = e.IdAgent
	INNER JOIN dbo.TeamAgentAssociation t ON e.IdAgent = t.IdAgent
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND a.ActivityType NOT IN (
			1
			,40
			,1000
			,1010
			,1020
			)
		AND t.IdTeam = @IdTeam
		AND (
			c.IdContactStatus = @IdContactStatus
			OR @IdContactStatus = 0
			)
	GROUP BY e.AgentNameFirst
	ORDER BY e.AgentNameFirst
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentActivitySummary
	TO [crm]