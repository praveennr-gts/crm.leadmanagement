SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData
GO

CREATE PROCEDURE [dbo].usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
	,@IdAgent VARCHAR(800) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IsPrimaryAccount BIT = 0
		,@AccessBrokerAgents BIT = 0

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IsPrimaryAccount = 1
	SET @AccessBrokerAgents = [dbo].[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'access-broker-agents')

	SELECT IdAgent
	INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation WITH (NOLOCK)
	WHERE IdTeam IN (
			SELECT a.IdTeam
			FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
			INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
			WHERE a.IdAgent = @IdAgent
				AND a.IsTeamLeader = 'Y'
				AND b.IdAccountGroup = @IdAccountGroup
			)

	SELECT TOP (@MaxNoOfAgents) IdAgent = CA.IdAgent
		,AgentName = CA.AgentNameFirst + ' ' + CA.AgentNameLast
		,IdAppUser = A.IdAppUser
		,AgentEmail = CA.AgentEmail
		,AuthenticationToken = A.AuthenticationToken
		,IdTeam = ISNULL((
				SELECT MAX(X.IdTeam)
				FROM dbo.Team X WITH (NOLOCK)
				INNER JOIN dbo.TeamAgentAssociation y WITH (NOLOCK) ON X.IdTeam = Y.IdTeam
				WHERE X.IdAccountGroup = CA.IdAccountGroup
					AND X.IdAccount = CA.IdAccount
					AND Y.IdAgent = CA.IdAgent
				), 0)
		,AgentDecodeSpokenLanguages = CAC.AgentDecodeSpokenLanguages
		,Active = CASE 
			WHEN A.IdAppUser IS NULL
				THEN 0
			ELSE 1
			END
	FROM dbo.Cache_Agent CA WITH (NOLOCK)
	INNER JOIN dbo.Cache_Agent_ContactInfo CAC WITH (NOLOCK) ON CA.IdAgent = CAC.IdAgent
		AND CA.IdWebsite = CAC.IdWebsite
	LEFT JOIN dbo.Appuser A WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND CA.IdAccountGroup = A.IdAccountGroup
		AND CA.IdAccount = A.IdAccount
		AND A.Active = 'Y'
		AND A.RecordType = 2
	WHERE CA.IdAccountGroup = @IdAccountGroup
		AND CA.IdWebsite = @IdWebsite
		AND (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR @IsPrimaryAccount = 0
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(CA.AgentNameFirst,'') + ' ' + ISNULL(CA.AgentNameLast,'') LIKE '%' + @SearchTerm + '%'
			)
		AND (
			ISNULL(@IdAgent, '') = ''
			OR (',' + @IdAgent + ',') LIKE ('%,' + CA.IdAgent + ',%')
			OR CA.IdAgent IN (
				SELECT IdAgent
				FROM #Cache_AgentTeamIdAgents
				)
			OR @AccessBrokerAgents = 1
			)
	ORDER BY CA.AgentNameFirst

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM dbo.Cache_Agent CA WITH (NOLOCK)
	WHERE CA.IdAccountGroup = @IdAccountGroup
		AND CA.IdWebsite = @IdWebsite
		AND (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR @IsPrimaryAccount = 0
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(CA.AgentNameFirst,'') + ' ' + ISNULL(CA.AgentNameLast,'') LIKE '%' + @SearchTerm + '%'
			)
		AND (
			ISNULL(@IdAgent, '') = ''
			OR (',' + @IdAgent + ',') LIKE ('%,' + CA.IdAgent + ',%')
			OR CA.IdAgent IN (
				SELECT IdAgent
				FROM #Cache_AgentTeamIdAgents
				)
			OR @AccessBrokerAgents = 1
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData
	TO [crm]