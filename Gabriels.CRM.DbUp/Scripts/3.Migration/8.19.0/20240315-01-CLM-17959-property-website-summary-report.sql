IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Property Website Summary Report'
			AND IdAccountGroup = 10
		)
BEGIN
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,AllowAgentAccess
		,StoredProcedureName
		,StoredProcedureParams
		,ReportGroupName
		,Active
		)
	VALUES (
		'Property Website Summary Report'
		,10
		,11
		,'N'
		,'usp_Report_GetPropertyWebsiteSummaryReport'
		,'StartDate,EndDate'
		,'Property Websites'
		,'Y'
		)
END