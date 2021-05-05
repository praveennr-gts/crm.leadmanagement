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
		,[PreviewThumbnail] [nvarchar](500)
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
		,[PreviewThumbnail]
		)
	SELECT 1010
		,'AFH - Version 2'
		,'http://propertywebsite-template-one.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-one.png'
	
	UNION ALL
	
	SELECT 1020
		,'Sleek'
		,'http://propertywebsite-template-two.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-two.png'
	
	UNION ALL
	
	SELECT 1030
		,'AFH - Version 1'
		,'http://propertywebsite-template-seven.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-seven.png'
	
	UNION ALL
	
	SELECT 1040
		,'DE - Light Theme'
		,'http://propertywebsite-template-three.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-three.png'
	
	UNION ALL
	
	SELECT 1050
		,'DE - Dark Theme'
		,'http://propertywebsite-template-four.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-four.png'
	
	UNION ALL
	
	SELECT 1060
		,'Hamburger'
		,'http://propertywebsite-template-five.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-five.png'
	
	UNION ALL
	
	SELECT 1070
		,'Estate'
		,'http://propertywebsite-template-six.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-six.png'
	
	UNION ALL
	
	SELECT 1080
		,'Top center logo'
		,'http://propertywebsite-template-eight.gabriels.net/'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/propertywebsite/themes/template-eight.png'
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

