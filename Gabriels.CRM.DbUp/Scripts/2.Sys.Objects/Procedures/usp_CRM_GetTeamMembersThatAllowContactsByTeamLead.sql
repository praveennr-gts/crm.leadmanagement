SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetTeamMembersThatAllowContactsByTeamLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTeamMembersThatAllowContactsByTeamLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetTeamMembersThatAllowContactsByTeamLead]
	@IdAppUser INT
AS
BEGIN

	;WITH CTE
	AS
	(
		SELECT IdAppUser, IdAccountGroup, IdAccount, IdRecord AS IdAgent, FirstName + ' ' + LastName AS AgentName FROM AppUser
		WHERE IdRecord IN
		(
			SELECT DISTINCT IdAgent FROM TeamAgentAssociation ta
			WHERE ta.IdTeam IN (SELECT t.IdTeam FROM Team t INNER JOIN TeamAgentAssociation ta ON t.IdTeam = ta.IdTeam
								WHERE IdAgent = (SELECT IdRecord FROM AppUser WHERE IdAppUser = @idappuser) 
								AND IsTeamLeader = 'Y'
								AND Active = 'Y')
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
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetTeamMembersThatAllowContactsByTeamLead
	TO [crm]