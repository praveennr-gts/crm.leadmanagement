UPDATE Configuration_EnvironmentVariable
SET VariableValue = (SELECT LOWER(NEWID()))
WHERE VariableName = 'ApplicationResourceVersion'