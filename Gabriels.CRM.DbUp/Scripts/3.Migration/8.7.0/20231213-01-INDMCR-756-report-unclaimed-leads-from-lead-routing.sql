IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Unclaimed Leads'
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
	SELECT 'Unclaimed Leads'
		,585
		,586
		,'N'
		,'usp_Report_GetUnclaimedLeads'
		,'StartDate,EndDate'
		,'Lead Management'
		,'Y'
END
GO