IF OBJECT_ID('usp_Configuration_GetLeadStatus') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetLeadStatus
GO

IF OBJECT_ID('usp_Report_GetLeadStatusCount') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadStatusCount
GO

IF OBJECT_ID('usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadReferral_Sources_Agents_Statuses_Categories
GO

IF OBJECT_ID('usp_GTS_UpdateLeadStatus') IS NOT NULL
	DROP PROCEDURE usp_GTS_UpdateLeadStatus
GO

IF OBJECT_ID('usp_CRM_UpdateLead') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateLead
GO

IF OBJECT_ID('usp_Report_GetLeadStatusSummary') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadStatusSummary
GO


