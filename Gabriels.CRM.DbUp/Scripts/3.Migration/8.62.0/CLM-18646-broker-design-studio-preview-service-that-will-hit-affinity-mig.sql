IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EnvironmentVariable
		WHERE VariableName = 'AdminPreviewUrl'
		)
BEGIN
	INSERT INTO Configuration_EnvironmentVariable (
		VariableName
		,VariableValue
		)
	SELECT 'AdminPreviewUrl'
		,'https://cityhomes.staging.gabriels.net'
END
GO

