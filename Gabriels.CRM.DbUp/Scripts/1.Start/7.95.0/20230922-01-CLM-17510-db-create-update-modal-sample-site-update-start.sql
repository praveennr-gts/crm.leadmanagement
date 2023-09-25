IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyWebsites_Themes'
			AND COLUMN_NAME = 'PreviewThumbnail'
		)
BEGIN
	ALTER TABLE Configuration_PropertyWebsites_Themes ADD PreviewThumbnail NVARCHAR(1000)
END
GO