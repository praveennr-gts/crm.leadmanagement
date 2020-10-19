DECLARE @AdminV4SSOUrl VARCHAR(800)
	,@DefaultURL VARCHAR(800)

IF DB_NAME() = 'CRM_Dev'
BEGIN
	SET @AdminV4SSOUrl = 'http://admintool.cms-staging.gabriels.net'
	SET @DefaultURL = 'http://admintool.cms-staging.gabriels.net'
END
ELSE
BEGIN
	SET @AdminV4SSOUrl = 'https://de.admintool.gabriels.net'
	SET @DefaultURL = 'http://admintool.gabriels.net'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AdminUrl
		WHERE IdWebsite = 526
		)
	INSERT INTO Configuration_AdminUrl (
		IdWebsite
		,AdminV4SSOUrl
		)
	SELECT 526
		,@AdminV4SSOUrl

UPDATE Configuration_EnvironmentVariable
SET VariableValue = @DefaultURL
WHERE VariableName = 'AdminV4SSOUrl'
GO
