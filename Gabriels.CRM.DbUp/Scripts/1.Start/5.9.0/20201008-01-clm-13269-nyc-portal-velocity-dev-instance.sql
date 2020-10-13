IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'brandingHeight'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD brandingHeight VARCHAR(50)
END
GO