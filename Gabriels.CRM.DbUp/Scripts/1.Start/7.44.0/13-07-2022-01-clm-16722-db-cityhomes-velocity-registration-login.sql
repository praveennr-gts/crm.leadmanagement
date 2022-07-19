

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.tables
		WHERE name = 'PostEmails_CityHomeAppUsers'			
		)
BEGIN
	CREATE TABLE PostEmails_CityHomeAppUsers (
		IdCityHomeAppUsers INT Identity(1, 1)
		,IdAppUser INT UNIQUE
		,DateCreated DATETIME
		,EmailNotification24Hrs BIT DEFAULT 0
		,EmailNotification48Hrs BIT DEFAULT 0
		)
END

