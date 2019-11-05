IF(DB_NAME()='CRM_Dev')
UPDATE Configuration_Website_Settings
SET LoginBackgroundImageUrl = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Steamboat/login-background-image.jpg'
	,LogoURL = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/SteamboatSIR/logo.svg'
WHERE IdWebsite = 412
GO