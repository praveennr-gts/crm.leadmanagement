IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'IsAgentTag'
			AND TABLE_NAME = 'Configuration_LeadConversion'
		)
	ALTER TABLE Configuration_LeadConversion ADD IsAgentTag BIT
GO