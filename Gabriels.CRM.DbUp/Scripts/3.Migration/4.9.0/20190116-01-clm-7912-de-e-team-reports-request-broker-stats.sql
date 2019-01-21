IF NOT EXISTS (
		SELECT 1
		FROM Report_Configuration
		WHERE IdAccountGroup = 526
			AND IdAccount = 537
			AND ReportName = 'E-Team Broker Stats Report'
		)
	INSERT INTO Report_Configuration(ReportName, IdAccountGroup, IdAccount, StoredProcedureName, StoredProcedureParams, AllowAgentAccess, ReportGroupName, Active)
	SELECT 'E-Team Broker Stats Report'
		,526
		,537
		,'usp_GetETeamBrokerStatsReport'
		,'StartDate,EndDate'
		,'N'
		,''
		,'Y'

GO