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
