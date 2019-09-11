UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomerServiceReport', 'true')
WHERE IdAccountGroup = 434
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EnvironmentVariable
		WHERE VariableName = 'CustomerServiceReportUrl'
		)
	INSERT INTO Configuration_EnvironmentVariable (
		VariableName
		,VariableValue
		)
	SELECT 'CustomerServiceReportUrl'
		,'http://10.80.7.25:8887/'