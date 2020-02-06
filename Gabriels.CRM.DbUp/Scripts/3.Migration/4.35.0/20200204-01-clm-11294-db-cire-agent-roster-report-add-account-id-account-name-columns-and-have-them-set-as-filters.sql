IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE IdAccountGroup = 170
			AND ReportName = 'Agent Roster Report'
		)
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,StoredProcedureName
		,StoredProcedureParams
		,AllowAgentAccess
		,ReportGroupName
		,Active
		)
	SELECT 'Agent Roster Report'
		,170
		,0
		,'usp_Report_GetOfficeAgentRoster'
		,'IdAgent,OfficeIdAccount'
		,'N'
		,'User Management'
		,'Y'

DECLARE @IdReport INT

SELECT @IdReport = IdReport
FROM Report_Configuration
WHERE ReportName = 'Agent Roster Report'
	AND IdAccountGroup = 0
	AND Active = 'Y'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DefaultReports
		WHERE IdReport = @IdReport
			AND IdWebsite = 170
		)
	INSERT INTO Configuration_DefaultReports (
		IdWebsite
		,IdReport
		,HideReport
		)
	SELECT 170
		,@IdReport
		,1
ELSE
	UPDATE Configuration_DefaultReports
	SET HideReport = 1
	WHERE IdReport = @IdReport
		AND IdWebsite = 170
GO
