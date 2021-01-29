IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadConversion_ContactTypes'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE Configuration_LeadConversion_ContactTypes

	ADD Title VARCHAR(500)
END

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadConversion'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE Configuration_LeadConversion

	ADD Title VARCHAR(500)
END