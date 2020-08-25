SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCompanyAgentsBySearchTerm') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCompanyAgentsBySearchTerm
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCompanyAgentsBySearchTerm] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
	,@IncludeAgentsWithoutUserAccounts BIT = 1
AS
BEGIN
	DECLARE @IdWebsite INT
		,@WebsiteUrl VARCHAR(500)

	SELECT @IdWebsite = IdWebSite
		,@WebsiteUrl = ISNULL(WebsiteUrl, '')
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	SELECT DISTINCT TOP (@Count) IdAppUser = ISNULL(b.IdAppUser, 0)
		,IdAgent = LOWER(a.IdAgent)
		,AgentName = ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '')
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON a.IdAccountGroup = cp.IdAccountGroup
		AND a.IdAccount = cp.IdAccount
	LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
		AND b.RecordType = 2
	LEFT JOIN dbo.AppUser_Contexts auc WITH (NOLOCK) ON b.IdAppUser = auc.IdAppUser
		AND auc.IsDefault = 1
	WHERE cp.Idwebsite = @Idwebsite
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '') LIKE '%' + @SearchTerm + '%'
			)
		AND (
			auc.Name NOT IN (
				'City Realty Consultant'
				,'Clearing Center Consultant'
				)
			OR auc.IdAppUserContext IS NULL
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
	ON [dbo].usp_CRM_GetCompanyAgentsBySearchTerm
	TO [crm]