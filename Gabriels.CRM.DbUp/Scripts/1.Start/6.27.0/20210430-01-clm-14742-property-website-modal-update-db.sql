IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'PropertyWebsite_Themes'
			)
		)
BEGIN
	CREATE TABLE PropertyWebsite_Themes (
		[ThemeId] INT
		,[Name] VARCHAR(300)
		,[PreviewURL] [nvarchar](500)
		)
END
GO

IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Configuration_PropertyWebsites_Themes'
			AND COLUMN_NAME = 'IdPropertyWebsiteTheme'
			)
		)
BEGIN

	ALTER TABLE Configuration_PropertyWebsites_Themes
	ADD FOREIGN KEY (IdPropertyWebsiteTheme) REFERENCES PropertyWebsite_Themes(ThemeId);
END
GO


