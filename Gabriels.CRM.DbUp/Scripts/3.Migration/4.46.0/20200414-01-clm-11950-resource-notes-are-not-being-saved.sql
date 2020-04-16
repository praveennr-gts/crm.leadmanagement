-- ADD OverwriteContactSyncAgentEmail Environment Variable
IF(EXISTS(SELECT * FROM Configuration_EnvironmentVariable 
				WHERE VariableName = 'OverwriteContactSyncAgentEmail'))
BEGIN
	DELETE FROM Configuration_EnvironmentVariable 
		WHERE VariableName = 'OverwriteContactSyncAgentEmail'
END

GO