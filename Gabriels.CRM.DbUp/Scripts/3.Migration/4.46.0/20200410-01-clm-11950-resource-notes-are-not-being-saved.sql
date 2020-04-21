-- ADD OverwriteContactSyncAgentEmail Environment Variable
IF(NOT EXISTS(SELECT * FROM Configuration_EnvironmentVariable 
				WHERE VariableName = 'OverwriteContactSyncAgentEmail'))
BEGIN
	INSERT INTO Configuration_EnvironmentVariable(VariableName, VariableValue)
	VALUES('OverwriteContactSyncAgentEmail', '')
END

GO