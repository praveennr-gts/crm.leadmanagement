IF OBJECT_ID('usp_CRM_GetCustomForms') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCustomForms
GO

IF OBJECT_ID('usp_Utility_PushCustomFormSubmission') IS NOT NULL
	DROP PROCEDURE usp_Utility_PushCustomFormSubmission
GO

IF OBJECT_ID('CustomForm_Configuration ') IS NOT NULL
	DROP TABLE CustomForm_Configuration
GO
