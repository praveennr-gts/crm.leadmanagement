IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_NotificationEmail_CarbonCopy_Recipients'
			)
		)
BEGIN
	CREATE TABLE Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite INT NOT NULL
		,IdNotificationType INT NOT NULL
		,CCAddress VARCHAR(500)
		,BCCAddress VARCHAR(500)
		)

	ALTER TABLE Configuration_NotificationEmail_CarbonCopy_Recipients ADD CONSTRAINT PK_Configuration_NotificationEmail_CarbonCopy_Recipients PRIMARY KEY (
		IdWebsite
		,IdNotificationType
		)
END