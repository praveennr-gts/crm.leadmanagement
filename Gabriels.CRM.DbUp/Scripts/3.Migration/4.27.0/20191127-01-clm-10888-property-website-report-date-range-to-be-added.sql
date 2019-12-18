UPDATE Report_Configuration
SET StoredProcedureName = 'usp_Report_GetPropertyWebsites'
	,StoredProcedureParams = 'StartDate,EndDate'
WHERE ReportName = 'Property Website Report'
	AND StoredProcedureName = 'usp_Report_GetPropertyWebsites_V1'
	AND Active = 'Y'
GO

IF OBJECT_ID('usp_Report_GetPropertyWebsites_V1') IS NOT NULL
	DROP PROCEDURE usp_Report_GetPropertyWebsites_V1
GO
