


IF NOT EXISTS (
		SELECT TOP 1 1 
		FROM Report_Configuration
		WHERE StoredProcedureName = 'usp_Report_GetAgentStatus'
		AND IdAccountGroup = 680
		)
BEGIN
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,StoredProcedureName
		,StoredProcedureParams
		,AllowAgentAccess
		,ReportGroupName
		,Active
		,AutoPopulate
		)
	SELECT ReportName = 'Agent Status'
		,IdAccountGroup = 680
		,IdAccount = 0
		,StoredProcedureName = 'usp_Report_GetAgentStatus'
		,StoredProcedureParams = 'StartDate,EndDate,SearchTerm,NoOfPropertyWebsites,NoOfEdits,RegistrationDate,CRMDate'
		,AllowAgentAccess = 'N'
		,ReportGroupName = ''
		,Active = 'Y'
		,AutoPopulate = NULL
END

