IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_ContactTypes'
			AND COLUMN_NAME = 'IsClientSpecific'
		)
BEGIN
	ALTER TABLE Configuration_Website_ContactTypes ADD IsClientSpecific INT NOT NULL DEFAULT(0)
END