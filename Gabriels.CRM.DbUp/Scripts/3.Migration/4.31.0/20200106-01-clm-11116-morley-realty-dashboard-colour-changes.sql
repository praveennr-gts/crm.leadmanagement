UPDATE Configuration_Website_Settings
SET ThemeName = 'morley'
	,LogoUrl = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/MorleyRealty/logo.svg'
	,FavIconURL = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/MorleyRealty/favicon.png'
WHERE IdWebsite = 552
GO

UPDATE Configuration_Feature
SET TemplateHeaderLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/morley.png'
WHERE IdAccountGroup = 552
GO
