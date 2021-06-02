IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_GoogleSync'
			)
		)
BEGIN
	CREATE TABLE Configuration_GoogleSync (
		[IdWebsite] INT
		,[Key] NVARCHAR(MAX)
		)
	
	INSERT INTO Configuration_GoogleSync(IdWebsite,[Key])
	SELECT 0,'{  "auth_uri": "https://accounts.google.com/o/oauth2/auth",  "token_uri": "https://accounts.google.com/o/oauth2/token",  "client_secret": "Q-4VWUqv-9vgni2F-K-CUUlL",  "client_id": "540132428322-q3tf4594t0c5q0mlg1k9mtlsjgtv37vs.apps.googleusercontent.com", "scope": "https://www.googleapis.com/auth/calendar%20https://www.googleapis.com/auth/contacts%20https://www.google.com/m8/feeds%20https://mail.google.com/", "crm_oauth_path": "google_oauth" }'

END
GO