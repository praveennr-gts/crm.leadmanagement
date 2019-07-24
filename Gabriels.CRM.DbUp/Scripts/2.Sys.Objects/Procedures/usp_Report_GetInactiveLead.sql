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
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdWebsite_Status INT = 0

	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite_Status = @IdWebsite

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	SELECT '<a target="_blank" href="/LeadDetail/' + CONVERT(VARCHAR(20), ISNULL(b.Idlead, '')) + '">' + ISNULL(a.Name, '') + '</a>' AS [Lead Name]
		,c.Name AS [Lead Status]
		,ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, '') AS [Lead Agent]
		,b.DateLastActive AS [Last Activity Date]
		,f.Description AS [Last Activity]
		,e.Comments AS [Last Activity Comments]
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.Configuration_LeadStatus c WITH (NOLOCK) ON b.IdLeadStatus = c.IdLeadStatus
		AND c.IdWebsite = @IdWebsite_Status
	LEFT JOIN dbo.Cache_Agent d WITH (NOLOCK) ON a.IdAgent = d.IdAgent
		AND d.IdWebsite = @IdWebsite
	INNER JOIN dbo.LeadActivity e WITH (NOLOCK) ON b.IdLead = e.IdLead
	INNER JOIN dbo.ActivityType f WITH (NOLOCK) ON e.ActivityType = f.ActivityType
	WHERE (
			a.IdAccount = @IdAccount
			OR (
				@IdAccount = 0
				AND b.LeadFlag = 'Company Lead'
				)
			)
		AND a.IdAccountGroup = @IdAccountGroup
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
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
	ON [dbo].[usp_Report_GetInactiveLead]
	TO [crm]