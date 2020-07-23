IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 166
		)
	AND NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE Description = 'Gmail Message Sent'
		)
	INSERT INTO ActivityType (
		ActivityType
		,Description
		)
	SELECT 166
		,'Gmail Message Sent'
GO

IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 167
		)
	AND NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE Description = 'Gmail Message Received'
		)
	INSERT INTO ActivityType (
		ActivityType
		,Description
		)
	SELECT 167
		,'Gmail Message Received'
GO

IF (DB_NAME() = 'CRM')
	UPDATE Configuration_EnvironmentVariable
	SET VariableValue = '{  "auth_uri": "https://accounts.google.com/o/oauth2/auth",  "token_uri": "https://accounts.google.com/o/oauth2/token",  "client_secret": "lwyNQw_bdAw09p7NL3taXWfd",  "client_id": "699592243783-l9ebnjq6b0tmn4mspbl7q5jr6du3k0ev.apps.googleusercontent.com", "scope": "https://www.googleapis.com/auth/calendar%20https://www.googleapis.com/auth/contacts%20https://www.google.com/m8/feeds%20https://mail.google.com/", "crm_oauth_path": "google_oauth" }'
	WHERE VariableName = 'GoogleSyncConfiguration'