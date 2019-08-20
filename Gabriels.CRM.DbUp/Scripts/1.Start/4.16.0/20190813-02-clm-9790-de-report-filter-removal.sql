IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'AutoPopulate'
		)
	ALTER TABLE Report_Configuration ADD AutoPopulate BIT