IF OBJECT_ID('usp_CRM_CreateAgentTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateAgentTeam
GO

IF OBJECT_ID('usp_CRM_UpdateAgentTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateAgentTeam
GO

IF OBJECT_ID('usp_CRM_DeleteAgentTeam') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteAgentTeam
GO

UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableViewTeamMembersListings', 'true')
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE P.[Key] IN (
		'add-edit-teams'
		,'delete-team'
		)
GO

DELETE
FROM [Permissions]
WHERE [Key] IN (
		'add-edit-teams'
		,'delete-team'
		)
GO
