SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAgentsBySearchTerm] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
	,@IncludeAgentsWithoutUserAccounts BIT = 1
AS
BEGIN
	DECLARE @IdWebsite INT
		,@WebsiteUrl VARCHAR(500)

	SELECT @IdWebsite = ClientIdWebSite
		,@WebsiteUrl = ISNULL(WebsiteUrl, '')
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	SELECT DISTINCT TOP (@Count) IdAppUser = ISNULL(b.IdAppUser, 0)
		,IdAgent = LOWER(a.IdAgent)
		,AgentName = ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '')
		,Email = a.AgentEmail
		,Phone1 = ISNULL(b.PrimaryPhone,a.AgentPhoneMobile)
		,Phone2 = ISNULL(b.SecondaryPhone,a.AgentPhoneOffice)
		,IdPhone1Type = b.PrimaryPhoneType
		,IdPhone2Type = b.SecondaryPhoneType
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN dbo.[vw_AppUser_AppUserContexts] b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
		AND b.RecordType = 2
		AND b.DefaultContext = 1
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CR ON CR.CorpIdWebsite = @Idwebsite
	WHERE (
			a.Idwebsite = @Idwebsite
			OR a.Idwebsite = CR.RegionIdWebsite
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '') LIKE '%' + @SearchTerm + '%'
			)
		AND (
			b.ContextName NOT IN (
				'City Realty Consultant'
				,'Clearing Center Consultant'
				)
			OR b.IdAppUserContext IS NULL
			)
		AND (
			@IncludeAgentsWithoutUserAccounts = 1
			OR (
				@IncludeAgentsWithoutUserAccounts = 0
				AND b.IdAppUser IS NOT NULL
				)
			)
	ORDER BY AgentName
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsBySearchTerm
	TO [crm]
