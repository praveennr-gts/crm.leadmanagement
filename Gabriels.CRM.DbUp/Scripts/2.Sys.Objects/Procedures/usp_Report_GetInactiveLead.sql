SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetInactiveLead') IS NOT NULL
	DROP PROCEDURE usp_Report_GetInactiveLead
GO

CREATE PROCEDURE [dbo].[usp_Report_GetInactiveLead] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdWebsite_Status INT
		,@AgentFlag BIT = 0
		,@AccountHierarchy NVARCHAR(200)
		,@ClientIdWebSite INT

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1
	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
		,@ClientIdWebSite = ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite_Status = @IdWebsite

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUser = @IdUser AND IsActive = 1

	SELECT '<a target="_blank" href="/ContactDetail/' + CONVERT(VARCHAR(20), ISNULL(a.IdContact, '')) + '">' + ISNULL(a.Firstname + ' ' + a.LastName, '') + '</a>' AS [Lead Name]
		,c.Name AS [Lead Status]
		,ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, '') AS [Lead Agent]
		,b.DateLastActive AS [Last Activity Date]
		,f.Description AS [Last Activity]
		,e.Comments AS [Last Activity Comments]
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.Configuration_ContactStatus c WITH (NOLOCK) ON a.IdContactStatus = c.IdContactStatus
		AND c.IdWebsite = @Idwebsite_Status
	LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON a.IdAgent = d.IdAgent
		AND d.IdWebsite = @ClientIdWebSite
	INNER JOIN dbo.LeadActivity e WITH (NOLOCK) ON b.IdLead = e.IdLead
	INNER JOIN dbo.ActivityType f WITH (NOLOCK) ON e.ActivityType = f.ActivityType
	LEFT JOIN @IdAgent T ON a.IdAgent = T.Value
	WHERE (
			a.IdAccount = @IdAccount
			OR (
				@IdAccount = 0
				AND b.LeadFlag = 'Company Lead'
				)
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND a.Active = 1
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND NOT EXISTS (
			SELECT *
			FROM dbo.LeadActivity WITH (NOLOCK)
			WHERE IdLead = e.IdLead
				AND IdLeadActivity > e.IdLeadActivity
			)
	ORDER BY b.DateLastActive
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetInactiveLead
	TO [crm]