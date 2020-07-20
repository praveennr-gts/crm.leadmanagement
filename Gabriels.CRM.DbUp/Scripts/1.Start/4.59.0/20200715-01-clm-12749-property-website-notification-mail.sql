IF OBJECT_ID('Configuration_Website_Notification') IS NULL
BEGIN
	CREATE TABLE Configuration_Website_Notification (
		IdWebsite INT NOT NULL
		,IdNotificationType INT NOT NULL
		,Active BIT
		)

	ALTER TABLE dbo.Configuration_Website_Notification ADD CONSTRAINT PK_Configuration_Website_Notification PRIMARY KEY (
		IdWebsite
		,IdNotificationType
		)
END