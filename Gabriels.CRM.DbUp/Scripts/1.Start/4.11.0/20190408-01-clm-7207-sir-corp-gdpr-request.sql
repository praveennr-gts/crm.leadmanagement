IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'RemovePortFolioUsers'
		)
	ALTER TABLE Configuration_Website_Settings ADD RemovePortFolioUsers BIT
GO

