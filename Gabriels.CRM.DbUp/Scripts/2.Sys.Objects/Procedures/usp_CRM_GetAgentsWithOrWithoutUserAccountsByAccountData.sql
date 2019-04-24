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

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT TOP (@MaxNoOfAgents) CA.IdAgent
		,CA.AgentNameFirst + ' ' + CA.AgentNameLast AS 'AgentName'
		,A.IdAppUser
	FROM dbo.Cache_Agent CA WITH (NOLOCK)
	LEFT JOIN dbo.Appuser A WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND CA.IdAccountGroup = A.IdAccountGroup
		AND CA.IdAccount = A.IdAccount
		AND A.Active = 'Y'
		AND A.RecordType = 2
	WHERE CA.IdAccountGroup = @IdAccountGroup
		AND CA.IdWebsite = @IdWebsite
		AND CA.IdAccount = @IdAccount
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR CA.AgentNameFirst + ' ' + CA.AgentNameLast LIKE '%' + @SearchTerm + '%'
			)
		AND (
			ISNULL(@IdAgent, '') = ''
			OR (',' + @IdAgent + ',') LIKE ('%,' + CA.IdAgent + ',%')
			)

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM dbo.Cache_Agent CA WITH (NOLOCK)
	LEFT JOIN dbo.Appuser A WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND CA.IdAccountGroup = A.IdAccountGroup
		AND CA.IdAccount = A.IdAccount
		AND A.Active = 'Y'
		AND A.RecordType = 2
	WHERE CA.IdAccountGroup = @IdAccountGroup
		AND CA.IdWebsite = @IdWebsite
		AND CA.IdAccount = @IdAccount
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR CA.AgentNameFirst + ' ' + CA.AgentNameLast LIKE '%' + @SearchTerm + '%'
			)
		AND (
			ISNULL(@IdAgent, '') = ''
			OR (',' + @IdAgent + ',') LIKE ('%,' + CA.IdAgent + ',%')
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsWithOrWithoutUserAccountsByAccountData
	TO [crm]