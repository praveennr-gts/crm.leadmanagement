DECLARE @AdminAPIUrl VARCHAR(50)

IF DB_NAME() = 'CRM_Dev'
BEGIN
	SET @AdminAPIUrl = 'http://api.admin-staging.gabriels.net'
END
ELSE
BEGIN
	SET @AdminAPIUrl = 'https://api.admintool.gabriels.net'
END

DELETE FROM Configuration_EnvironmentVariable WHERE VariableName = 'AdminAPIUrl'
INSERT INTO Configuration_EnvironmentVariable(VariableName, VariableValue)
VALUES('AdminAPIUrl', @AdminAPIUrl)