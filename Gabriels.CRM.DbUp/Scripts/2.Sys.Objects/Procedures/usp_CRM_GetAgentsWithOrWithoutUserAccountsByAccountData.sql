SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
	,@IdAgent VARCHAR(800) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@AccessBrokerAgents BIT = 0
		,@AccountHierarchy NVARCHAR(200)
		,@IdConsultants NVARCHARTVP

	SET @AccessBrokerAgents = [dbo].[udf_IsUserAuthorizedByContext](@IdAppUserContext, 'access-broker-agents')

	--05/12/15: CLM-1103 - Return largest IdTeam value for each Agent only	
	IF @IdAccount = 0
		AND @IdAccountGroup = 0
	BEGIN
		CREATE TABLE #Agents (
			OrderNo INT
			,IdAgent VARCHAR(50)
			)

		INSERT INTO #Agents
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@IdAgent, ',') a
		WHERE ISNULL(a.Value, '') <> ''
		ORDER BY a.Id

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.Cache_Agent WITH (NOLOCK)
		WHERE IdAgent IN (
				SELECT IdAgent
				FROM #Agents
				WHERE OrderNo = 1
				)
	END

	SELECT @IdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO @IdConsultants
	SELECT A.IdAgent
	FROM [vw_AppUser_AppUserContexts] A
	INNER JOIN AppUser_Context_Roles ACR ON A.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN RolePermissions RP ON RP.IdRole = ACR.IdRole
	INNER JOIN [Permissions] P ON P.IdPermission = RP.IdPermission
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND A.Active = 'Y'
		AND P.[Key] IN (
			'has-city-realty-consultant-behavior'
			,'has-clearing-center-consultant-behavior'
			)
		AND A.AccountHierarchy LIKE @AccountHierarchy + '%'

	SELECT *
	INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo a WITH (NOLOCK)
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.RegionIdWebsite = a.IdWebsite
		AND CCRM.CorpIdWebsite = @IdWebsite
	LEFT JOIN @IdConsultants C ON a.IdAgent = C.[Value]
	WHERE (
			a.IdWebsite = @IdWebsite
			OR CCRM.CorpIdWebsite IS NOT NULL
			)
		AND C.[Value] IS NULL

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
		,AgentDecodeSpokenLanguages = CA.AgentDecodeSpokenLanguages
		,Active = CASE 
			WHEN A.IdAppUser IS NULL
				THEN 0
			ELSE 1
			END
	FROM dbo.#Cache_Agent_ContactInfo_Temp CA
	LEFT JOIN dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK) ON CA.IdAgent = A.IdAgent
		AND CA.IdAccountGroup = A.IdAccountGroup
		AND CA.IdAccount = A.IdAccount
		AND A.Active = 'Y'
		AND A.RecordType = 2
		AND A.DefaultContext = 1
	WHERE (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR CA.AgentNameFirst + ' ' + CA.AgentNameLast LIKE '%' + @SearchTerm + '%'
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

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM #Cache_Agent_ContactInfo_Temp CA WITH (NOLOCK)
	WHERE (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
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