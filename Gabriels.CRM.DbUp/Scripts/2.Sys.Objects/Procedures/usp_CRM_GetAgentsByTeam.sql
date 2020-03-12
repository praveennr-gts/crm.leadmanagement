SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByTeam
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByTeam] @IdTeam VARCHAR(200)
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	SELECT TOP (@MaxNoOfAgents) b.IdAgent
		,c.FirstName + ' ' + c.LastName AS 'AgentName'
		,c.IdAppUser
	FROM dbo.Team a WITH (NOLOCK)
	INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
	INNER JOIN dbo.Appuser c WITH (NOLOCK) ON b.IdAgent = c.IdRecord
		AND a.IdAccountGroup = c.IdAccountGroup
		AND c.RecordType = 2
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdRecord = d.IdAgent
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON d.IdAccountGroup = cp.IdAccountGroup
		AND d.IdAccount = cp.IdAccount
	INNER JOIN AppUser_Contexts ac WITH (NOLOCK) ON c.IdAppUser = ac.IdAppUser
	INNER JOIN AppUser_Context_Roles acr WITH (NOLOCK) ON ac.IdAppUserContext = acr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON acr.IdRole = r.IdRole
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.FirstName + ' ' + c.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND r.RoleName NOT IN (
			'Clearing Center Consultant'
			,'City Realty Consultant'
			)

	SELECT Count(*) AS 'TotalNoOfAgents'
	FROM dbo.Team a WITH (NOLOCK)
	INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
	INNER JOIN dbo.Appuser c WITH (NOLOCK) ON b.IdAgent = c.IdRecord
		AND a.IdAccountGroup = c.IdAccountGroup
		AND c.RecordType = 2
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdRecord = d.IdAgent --- AND d.IdWebsite=@IdWebsite
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON d.IdAccountGroup = cp.IdAccountGroup
		AND d.IdAccount = cp.IdAccount
	INNER JOIN AppUser_Contexts ac WITH (NOLOCK) ON c.IdAppUser = ac.IdAppUser
	INNER JOIN AppUser_Context_Roles acr WITH (NOLOCK) ON ac.IdAppUserContext = acr.IdAppUserContext
	INNER JOIN Roles r WITH (NOLOCK) ON acr.IdRole = r.IdRole
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.FirstName + ' ' + c.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND r.RoleName NOT IN (
			'Clearing Center Consultant'
			,'City Realty Consultant'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByTeam
	TO [crm]

