UPDATE Configuration_EnvironmentVariable
SET VariableValue = REPLACE(VariableValue, '<maxBufferPoolSize>524288</maxBufferPoolSize>', '<maxBufferPoolSize>2097152</maxBufferPoolSize>')
WHERE VariableName = 'DXServiceModelConfiguration'
GO