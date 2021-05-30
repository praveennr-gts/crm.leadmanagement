IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_Office365Sync'
			)
		)
BEGIN
	CREATE TABLE Configuration_Office365Sync (
		[IdWebsite] INT
		,[Key] NVARCHAR(MAX)
		)
	
	INSERT INTO Configuration_Office365Sync(IdWebsite,[Key])
	SELECT 0,'{  "auth_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/authorize",  "token_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/token",  "client_secret": "*}!0&m(})(FPW?v4?z*$d(g(!)*vI!]F%)6]",  "client_id": "fcbcf23e-8697-420b-9b24-fc3deafeb298",  "scope": "openid+offline_access+https://outlook.office365.com/EWS.AccessAsUser.All", "crm_oauth_path": "office365_oauth" }'

END
GO