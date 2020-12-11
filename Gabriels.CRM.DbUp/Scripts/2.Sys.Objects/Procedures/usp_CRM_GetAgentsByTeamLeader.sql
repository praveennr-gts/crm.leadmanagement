SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByTeamLeader') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByTeamLeader
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByTeamLeader] @IdAppUserContext INT
	,@SearchTerm VARCHAR(50) = NULL
	,@MaxNoOfAgents INT = 50
AS
BEGIN
	DECLARE @IdAgent VARCHAR(100)
		,@IdAccountGroup INT

	SELECT @IdAgent = IdAgent
		,@IdAccountGroup = IdAccountGroup
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT TOP (@MaxNoOfAgents) a.FirstName + ' ' + a.LastName AS AgentName
		,a.IdAgent AS IdAgent
	FROM dbo.vw_AppUser_AppUserContexts a
	INNER JOIN TeamAgentAssociation b ON a.IdAgent = b.IdAgent
	INNER JOIN Team c ON b.IdTeam = c.IdTeam
	WHERE c.Active = 'Y'
		AND a.Active = 'Y'
		AND b.IdTeam IN (
			SELECT IdTeam
			FROM TeamAgentAssociation
			WHERE IdAgent = @IdAgent
				AND IsTeamLeader = 'Y'
			)
		AND c.IdAccountGroup = @IdAccountGroup
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND a.DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByTeamLeader
	TO [crm]