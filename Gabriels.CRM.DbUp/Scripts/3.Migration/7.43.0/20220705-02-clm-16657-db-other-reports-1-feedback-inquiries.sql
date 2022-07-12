IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Feedback Inquiries'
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
	SELECT 'Feedback Inquiries'
		,680
		,0
		,'usp_Report_GetFeedbackInquiries'
		,'StartDate,EndDate,SearchTerm,Message,RateTheSite,VisitorType'
		,'N'
		,'Listing & Buildings'
		,'Y'
		,NULL
END