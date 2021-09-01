IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Region_Feature'
			AND COLUMN_NAME = 'IdAccount'
		)
BEGIN
	ALTER TABLE Configuration_Region_Feature ADD IdAccount INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Region_Feature'
			AND COLUMN_NAME = 'Disclaimer'
		)
BEGIN
	ALTER TABLE Configuration_Region_Feature ADD Disclaimer NVARCHAR(MAX)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Region_Feature'
			AND COLUMN_NAME = 'IdAccountGroup'
		)
BEGIN
	ALTER TABLE Configuration_Region_Feature ADD IdAccountGroup INT
END
GO

