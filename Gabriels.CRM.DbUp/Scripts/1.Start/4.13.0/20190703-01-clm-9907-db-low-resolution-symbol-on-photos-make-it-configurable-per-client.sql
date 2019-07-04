IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'LowResolutionLimit'
			AND TABLE_NAME = 'Configuration_Feature'
		)
	ALTER TABLE Configuration_Feature ADD LowResolutionLimit INT NULL
GO

UPDATE Configuration_Feature
SET LowResolutionLimit = 1599
WHERE IdAccountGroup = 562
GO
