SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByTeam
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByTeam] @IdTeam VARCHAR(200)	
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	SELECT TOP (@MaxNoOfAgents) b.IdAgent
		,c.FirstName + ' ' + c.LastName AS 'AgentName'
		,c.IdAppUser
	FROM dbo.Team a WITH (NOLOCK)
	INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
	INNER JOIN dbo.vw_AppUser_AppUserContexts c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
		AND a.IdAccountGroup = c.IdAccountGroup
		AND c.RecordType = 2
		AND c.DefaultContext = 1
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdAgent = d.IdAgent
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON d.IdAccountGroup = cp.IdAccountGroup
		AND d.IdAccount = cp.IdAccount
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.FirstName + ' ' + c.LastName LIKE '%' + @SearchTerm + '%'
			)

	SELECT Count(*) AS 'TotalNoOfAgents'
	FROM dbo.Team a WITH (NOLOCK)
	INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
	INNER JOIN dbo.vw_AppUser_AppUserContexts c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
		AND a.IdAccountGroup = c.IdAccountGroup
		AND c.RecordType = 2
		AND c.DefaultContext = 1
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdAgent = d.IdAgent
	INNER JOIN Cache_ParentAccounts cp WITH (NOLOCK) ON d.IdAccountGroup = cp.IdAccountGroup
		AND d.IdAccount = cp.IdAccount
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.FirstName + ' ' + c.LastName LIKE '%' + @SearchTerm + '%'
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByTeam
	TO [crm]