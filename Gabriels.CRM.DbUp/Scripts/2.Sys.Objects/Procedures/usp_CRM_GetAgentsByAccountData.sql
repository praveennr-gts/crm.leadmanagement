SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByAccountData') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByAccountData
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByAccountData] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SET @MaxNoOfAgents = ISNULL(@MaxNoOfAgents, 50)

	SELECT TOP (@MaxNoOfAgents) b.IdAgent
		,a.FirstName + ' ' + a.LastName AS 'AgentName'
		,a.IdAppUser
	FROM dbo.Appuser a WITH (NOLOCK)
	INNER JOIN Cache_Agent b WITH (NOLOCK) ON b.IdAgent = a.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 'Y'
		AND a.RecordType = 2
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)

	SELECT COUNT(*) AS 'TotalNoOfAgent'
	FROM dbo.Appuser a WITH (NOLOCK)
	INNER JOIN Cache_Agent b WITH (NOLOCK) ON b.IdAgent = a.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND b.IdWebsite = @IdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 'Y'
		AND a.RecordType = 2
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByAccountData
	TO [crm]