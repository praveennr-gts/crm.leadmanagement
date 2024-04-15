IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyWebsites_Themes'
			AND COLUMN_NAME = 'PreviewURL'
		)
BEGIN
	ALTER TABLE Configuration_PropertyWebsites_Themes ADD PreviewURL NVARCHAR(1000)
END
GO

