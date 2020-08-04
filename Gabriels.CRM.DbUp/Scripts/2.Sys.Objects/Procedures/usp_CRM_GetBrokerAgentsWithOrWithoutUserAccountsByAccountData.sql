SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBrokerAgentsWithOrWithoutUserAccountsByAccountData ') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBrokerAgentsWithOrWithoutUserAccountsByAccountData
GO

CREATE PROCEDURE [dbo].usp_CRM_GetBrokerAgentsWithOrWithoutUserAccountsByAccountData @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdConsultants NVARCHARTVP

	SELECT @IdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	INSERT INTO @IdConsultants
	SELECT A.IdRecord
	FROM Appuser A
	INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser AND AC.IsDefault = 1
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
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
	FROM #Cache_Agent_ContactInfo_Temp CA
	LEFT JOIN dbo.Appuser A WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND CA.IdAccountGroup = A.IdAccountGroup
		AND CA.IdAccount = A.IdAccount
		AND A.Active = 'Y'
		AND A.RecordType = 2
	WHERE (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR CA.AgentNameFirst + ' ' + CA.AgentNameLast LIKE '%' + @SearchTerm + '%'
			)

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM #Cache_Agent_ContactInfo_Temp CA WITH (NOLOCK)
	WHERE (
			CA.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
			)		
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBrokerAgentsWithOrWithoutUserAccountsByAccountData
	TO [crm]