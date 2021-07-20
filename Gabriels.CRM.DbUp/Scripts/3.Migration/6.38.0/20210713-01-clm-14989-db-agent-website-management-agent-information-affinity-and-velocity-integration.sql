IF NOT EXISTS (
		SELECT *
		FROM Configuration_EnvironmentVariable
		WHERE VariableName = 'AgentSyncOnAffinityAPI'
		)
BEGIN
	INSERT INTO Configuration_EnvironmentVariable (
		VariableName
		,VariableValue
		)
	SELECT 'AgentSyncOnAffinityAPI'
		,'https://api-stg.admintool.gabriels.net/api/Agent'
END
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableAgentSyncOnAffinity', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 618
GO

IF (DB_NAME() = 'CRM')
	UPDATE Configuration_EnvironmentVariable
	SET VariableValue = 'https://api.admintool.gabriels.net/api/agent'
	WHERE VariableName = 'AgentSyncOnAffinityAPI'


GO

