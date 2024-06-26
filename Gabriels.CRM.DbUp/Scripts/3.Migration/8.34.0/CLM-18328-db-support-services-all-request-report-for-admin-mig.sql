IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE IdAccountGroup = 493
			AND ReportName = 'Support Service Requests Report'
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
	SELECT 'Support Service Requests Report'
		,493
		,495
		,'N'
		,'usp_Report_GetSupportServiceRequests'
		,'StartDate,EndDate,AssignedIdAppuser,IdProductType,IdTicketStatusType,IdTicketType'
		,'Support Service'
		,'Y'
END