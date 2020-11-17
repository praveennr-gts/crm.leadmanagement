IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_ContactManagerColumns'
		)
BEGIN
	CREATE TABLE Configuration_ContactManagerColumns (
		[IdWebsite] INT
		,[Configuration] VARCHAR(MAX)
		)
END
GO
