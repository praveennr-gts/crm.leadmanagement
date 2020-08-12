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
	SELECT DISTINCT TOP (@MaxNoOfAgents) b.IdAgent
		,a.FirstName + ' ' + a.LastName AS 'AgentName'
		,a.IdAppUser
	FROM dbo.Appuser a WITH (NOLOCK)
	INNER JOIN Cache_Agent b WITH (NOLOCK) ON b.IdAgent = a.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
	INNER JOIN AppUser_Contexts ac WITH (NOLOCK) ON a.IdAppUser = ac.IdAppUser AND ac.IsDefault = 1
	INNER JOIN AppUser_Context_Roles acr WITH (NOLOCK) ON ac.IdAppUserContext = acr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON acr.IdRole = r.IdRole
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 'Y'
		AND a.RecordType = 2
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND r.RoleName NOT IN (
			'Clearing Center Consultant'
			,'City Realty Consultant'
			)

	SELECT COUNT(DISTINCT a.IdRecord) AS 'TotalNoOfAgent'
	FROM dbo.Appuser a WITH (NOLOCK)
	INNER JOIN Cache_Agent b WITH (NOLOCK) ON b.IdAgent = a.IdRecord
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
	INNER JOIN AppUser_Contexts ac WITH (NOLOCK) ON a.IdAppUser = ac.IdAppUser AND ac.IsDefault = 1
	INNER JOIN AppUser_Context_Roles acr WITH (NOLOCK) ON ac.IdAppUserContext = acr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON acr.IdRole = r.IdRole
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 'Y'
		AND a.RecordType = 2
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND r.RoleName NOT IN (
			'Clearing Center Consultant'
			,'City Realty Consultant'
			)
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByAccountData
	TO [crm]