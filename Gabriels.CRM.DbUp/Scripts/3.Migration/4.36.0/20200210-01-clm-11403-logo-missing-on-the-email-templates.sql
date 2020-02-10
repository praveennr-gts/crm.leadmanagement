UPDATE Configuration_Feature
SET TemplateHeaderLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/Steamboat.png'
WHERE IdAccountGroup = 10
	AND IdAccount = 3336

UPDATE Configuration_Website_Settings
SET FavIconURL = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/SirAffiliates/favicon.png'
WHERE IdWebsite = 412
GO
