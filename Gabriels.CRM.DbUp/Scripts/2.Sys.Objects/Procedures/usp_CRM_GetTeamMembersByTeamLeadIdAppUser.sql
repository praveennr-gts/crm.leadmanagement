SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTeamMembersByTeamLeadIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTeamMembersByTeamLeadIdAppUser
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTeamMembersByTeamLeadIdAppUser] @IdAppUserContext INT
AS
BEGIN
		;

	WITH CTE
	AS (
		SELECT IdAppUser
			,IdAccountGroup
			,IdAccount
			,IdAgent AS IdAgent
			,FirstName + ' ' + LastName AS AgentName
		FROM [vw_AppUser_AppUserContexts]
		WHERE IdAgent IN (
				SELECT DISTINCT IdAgent
				FROM TeamAgentAssociation ta
				WHERE ta.IdTeam IN (
						SELECT t.IdTeam
						FROM Team t
						INNER JOIN TeamAgentAssociation ta ON t.IdTeam = ta.IdTeam
						WHERE IdAgent = (
								SELECT IdAgent
								FROM AppUser_Contexts
								WHERE IdAppUserContext = @IdAppUserContext
								)
							AND IsTeamLeader = 'Y'
							AND Active = 'Y'
						)
				)
		)
	SELECT *
	FROM CTE
	WHERE IdAppuser NOT IN (
			SELECT IdAppuser
			FROM AppUser_Features
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'disableTeamLeadToViewYourContacts') = 'true'
			)
END

GRANT EXEC
	ON [dbo].usp_CRM_GetTeamMembersByTeamLeadIdAppUser
	TO [crm]