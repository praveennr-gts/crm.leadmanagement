UPDATE Configuration_Website_Settings
SET ThemeName = 'sir'
WHERE IdWebsite = 180
GO

UPDATE Configuration_PropertyWebsites_Themes
SET PreviewThumbnail = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/sir-template-two-2.png'
WHERE IdPropertyWebsiteTheme = 1020
	AND IdWebsite = 180
GO

UPDATE Configuration_PropertyWebsites_Themes
SET PreviewThumbnail = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/sir-template-one-1.png'
WHERE IdPropertyWebsiteTheme = 1010
	AND IdWebsite = 180
GO

UPDATE Configuration_PropertyWebsites_Themes
SET PreviewThumbnail = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/sir-template-seven-7.png'
WHERE IdPropertyWebsiteTheme = 1070
	AND IdWebsite = 180
GO

UPDATE Configuration_PropertyWebsites_Themes
SET PreviewThumbnail = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/sir-template-six-6.png'
WHERE IdPropertyWebsiteTheme = 1060
	AND IdWebsite = 180
GO

UPDATE Configuration_PropertyWebsites_Themes
SET PreviewThumbnail = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/sir-template-three-3.png'
WHERE IdPropertyWebsiteTheme = 1030
	AND IdWebsite = 180
GO