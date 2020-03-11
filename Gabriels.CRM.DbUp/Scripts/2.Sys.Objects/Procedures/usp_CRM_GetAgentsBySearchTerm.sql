SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsBySearchTerm') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsBySearchTerm
GO

CREATE PROCEDURE usp_CRM_GetAgentsBySearchTerm @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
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

	SELECT DISTINCT TOP (@Count) IdAgent = LOWER(a.IdAgent)
		,AgentName = ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '')
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON A.IdAccountGroup = cp.IdAccountGroup
		AND A.IdAccount = cp.IdAccount
	LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
	WHERE (
			cp.ClientIdWebSite = @IdWebsite
			OR cp.IdWebsite = @IdWebsite
			)
		AND (
			b.RecordType NOT IN (
				5
				,6
				,7
				)
			OR b.RecordType IS NULL
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR ISNULL(a.AgentNameFirst, '') + ISNULL(' ' + a.AgentNameLast, '') LIKE '%' + @SearchTerm + '%'
			)
	ORDER BY AgentName
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsBySearchTerm
	TO [crm]