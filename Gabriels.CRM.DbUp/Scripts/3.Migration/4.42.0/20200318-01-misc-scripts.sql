--DROP usp_CRM_GetTeamMembersByIdAppUser
IF OBJECT_ID('usp_CRM_GetTeamMembersByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetTeamMembersByIdAppUser
GO