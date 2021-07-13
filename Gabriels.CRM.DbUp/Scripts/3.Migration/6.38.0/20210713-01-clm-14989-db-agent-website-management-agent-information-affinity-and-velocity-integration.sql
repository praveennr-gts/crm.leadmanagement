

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
	SELECT 
		'AgentSyncOnAffinityAPI'
		,'http://api.admin-staging.gabriels.net/api/Agent'
END
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableAgentSyncOnAffinity', 'false')
FROM Configuration_Feature A
WHERE IdAccountGroup = 618
GO

