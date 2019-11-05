IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadConversion'
			AND COLUMN_NAME = 'IdTag'
		)
	ALTER TABLE Configuration_LeadConversion ADD IdTag INT
GO