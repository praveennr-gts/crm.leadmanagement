SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByIdAppUserContext') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByIdAppUserContext
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByIdAppUserContext] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
AS
BEGIN
	DECLARE @IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@IdAgent VARCHAR(50) = NULL
		,@IsPrimaryAccount BIT = 0
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdConsultants NVARCHARTVP
		,@IdAccountGroup INT

	SELECT @IdWebsite = ClientIdWebSite
		,@IdAccountGroup = b.IdAccountGroup
		,@WebsiteUrl = ISNULL(WebsiteUrl, '')
		,@IdAgent = CASE 
			WHEN c.RecordType > 2
				THEN NULL
			ELSE IdRecord
			END
		,@IdAccount = c.IdAccount
		,@AccountHierarchy = c.AccountHierarchy
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN AppUser c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IsPrimaryAccount = 1
	END

	INSERT INTO @IdConsultants
	SELECT A.IdRecord
	FROM Appuser A
	INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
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

	SELECT TOP (@Count) IdAgent = LOWER(a.IdAgent)
		,AgentName = ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '')
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
	LEFT JOIN @IdConsultants c ON c.[Value] = b.IdRecord
	LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CC WITH (NOLOCK) ON a.IdWebsite = CC.RegionIdWebsite
	WHERE (
			a.IdWebsite = @IdWebsite
			OR @IdWebsite = CC.CorpIdWebsite
			)
		AND (
			b.RecordType = 2
			OR b.RecordType IS NULL
			)
		AND (
			@IsPrimaryAccount = 1
			OR @IdAccount = 0
			OR a.IdAccount = @IdAccount
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '') LIKE '%' + @SearchTerm + '%'
			)
		AND (
			a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
			OR a.IdAgent IN (
				SELECT IdAgent
				FROM TeamAgentAssociation
				WHERE IdTeam IN (
						SELECT a.IdTeam
						FROM Team a WITH (NOLOCK)
						INNER JOIN TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
						WHERE a.Active = 'Y'
							AND b.IdAgent = ISNULL(@IdAgent, '')
							AND IsTeamLeader = 'Y'
						)
				)
			)
		AND c.[Value] IS NULL
	ORDER BY a.AgentNameFirst
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetAgentsByIdAppUserContext]
	TO [crm]