IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'UserSignupNotification'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD UserSignupNotification INT NOT NULL DEFAULT(1)
END
GO

UPDATE Configuration_Website_Settings
SET UserSignupNotification = 0
WHERE IdWebsite = 452