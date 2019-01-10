SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByTeam
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByTeam] @IdTeam INT
	,@IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND b.IdTeam = @IdTeam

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
		AND d.IdWebsite = @IdWebsite
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.FirstName + ' ' + c.LastName LIKE '%' + @SearchTerm + '%'
			)

	SELECT Count(*) AS 'TotalNoOfAgents'
	FROM dbo.Team a WITH (NOLOCK)
	INNER JOIN dbo.TeamAgentAssociation b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
	INNER JOIN dbo.Appuser c WITH (NOLOCK) ON b.IdAgent = c.IdRecord
		AND a.IdAccountGroup = c.IdAccountGroup
		AND c.RecordType = 2
	INNER JOIN dbo.Cache_Agent d WITH (NOLOCK) ON c.IdAccountGroup = d.IdAccountGroup
		AND c.IdRecord = d.IdAgent
		AND d.IdWebsite = @IdWebsite
	WHERE a.IdTeam = @IdTeam
		AND c.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByTeam
	TO [crm]