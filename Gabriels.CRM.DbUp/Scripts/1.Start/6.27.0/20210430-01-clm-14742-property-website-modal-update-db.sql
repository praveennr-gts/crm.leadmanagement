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
		,PRIMARY KEY (ThemeId)
		)
END
GO

IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'PropertyWebsite_Themes'
			)
		)
BEGIN
	INSERT INTO [PropertyWebsite_Themes] (
		[ThemeId]
		,[Name]
		,[PreviewURL]
		)
	SELECT 1010
		,'AFH - Version 2'
		,'http://propertywebsite-template-one.gabriels.net/'
	
	UNION ALL
	
	SELECT 1020
		,'Sleek'
		,'http://propertywebsite-template-two.gabriels.net/'
	
	UNION ALL
	
	SELECT 1030
		,'AFH - Version 1'
		,'http://propertywebsite-template-seven.gabriels.net/'
	
	UNION ALL
	
	SELECT 1040
		,'DE - Light Theme'
		,'http://propertywebsite-template-three.gabriels.net/'
	
	UNION ALL
	
	SELECT 1050
		,'DE - Dark Theme'
		,'http://propertywebsite-template-four.gabriels.net/'
	
	UNION ALL
	
	SELECT 1060
		,'Hamburger'
		,'http://propertywebsite-template-five.gabriels.net/'
	
	UNION ALL
	
	SELECT 1070
		,'Estate'
		,'http://propertywebsite-template-six.gabriels.net/'
	
	UNION ALL
	
	SELECT 1080
		,'Top center logo'
		,'http://propertywebsite-template-eight.gabriels.net/'
END
GO

UPDATE Configuration_PropertyWebsites_Themes
SET IdPropertyWebsiteTheme = 1010
WHERE IdPropertyWebsiteTheme IN (
		10
		,130
		,2030
		,40
		)
GO

UPDATE Configuration_PropertyWebsites_Themes
SET IdPropertyWebsiteTheme = 1080
WHERE IdPropertyWebsiteTheme = - 1
AND ThemeName = 'Top center logo'
GO

UPDATE Listing_PropertyWebsite
SET IdTemplate = 1010
WHERE IdTemplate IN (
		10
		,130
		,2030
		,40
		)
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
	ALTER TABLE Configuration_PropertyWebsites_Themes ADD FOREIGN KEY (IdPropertyWebsiteTheme) REFERENCES PropertyWebsite_Themes (ThemeId);
END
GO

