IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_InternalRecipients'
		)
BEGIN
	CREATE TABLE Configuration_InternalRecipients (
		IdWebsite INT
		,Email VARCHAR(150)
		)
END
GO
