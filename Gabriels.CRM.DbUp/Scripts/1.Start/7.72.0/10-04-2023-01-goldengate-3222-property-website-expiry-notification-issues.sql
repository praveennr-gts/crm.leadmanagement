IF NOT EXISTS (
		SELECT TOP 1 1
		FROM SYS.TABLES
		WHERE NAME = 'Configuration_ClientLogoPropertyWebsiteExpiration'
		)
BEGIN
	CREATE TABLE Configuration_ClientLogoPropertyWebsiteExpiration (
		IdWebsite INT UNIQUE
		,TemplateLogo VARCHAR(500)
		)
END

GO