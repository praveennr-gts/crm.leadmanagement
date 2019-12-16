UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'http://admintool.cms-staging.gabriels.net'
WHERE VariableName = 'AdminV4SSOUrl'

IF(DB_NAME()= 'CRM' OR DB_NAME()= 'CRM_GTS')
	UPDATE Configuration_EnvironmentVariable
	SET VariableValue = 'https://de.admintool.gabriels.net'
	WHERE VariableName = 'AdminV4SSOUrl'