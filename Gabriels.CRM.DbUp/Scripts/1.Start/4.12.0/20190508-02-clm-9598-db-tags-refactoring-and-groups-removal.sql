IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Tags'
			AND COLUMN_NAME = 'IsCompanySendOnly'
		)
	ALTER TABLE Configuration_Tags ADD IsCompanySendOnly BIT
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ApprovalQueue_Tasks_EmailDetails'
			AND COLUMN_NAME = 'IdContactGroups'
		)
	ALTER TABLE ApprovalQueue_Tasks_EmailDetails DROP COLUMN IdContactGroups
GO

IF OBJECT_ID('usp_CRM_CreateContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateContactGroup
GO

IF OBJECT_ID('usp_CRM_CreateContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteContactGroup
	
GO

IF OBJECT_ID('usp_CRM_GetContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroup
	
GO

IF OBJECT_ID('usp_CRM_GetContactGroupsByAccountData') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroupsByAccountData
	
GO

IF OBJECT_ID('usp_CRM_GetContactGroupsByIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroupsByIds
	
GO

IF OBJECT_ID('usp_CRM_GetContactGroupsByKeys') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactGroupsByKeys
	
GO

IF OBJECT_ID('usp_CRM_MoveContactGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_MoveContactGroup