UPDATE Configuration_Feature
SET TemplateHeaderLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/velocity.png'
WHERE IdAccountGroup = 434

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Settings
		WHERE IdWebsite = 434
		)
BEGIN
	INSERT INTO Configuration_Website_Settings (
		IdWebsite
		,Name
		,IdAccountGroup
		,IdAccount
		,Title
		,ThemeName
		,LogoUrl
		,FavIconURL
		,UserSignupNotification
		,ListingsQueryAccountFilterType
		,LeadNotificationForNonRegisteredAgents
		)
	SELECT 434
		,'Gabriels CRM'
		,434
		,435
		,'Gabriels CRM'
		,''
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Velocity/logo.svg'
		,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Velocity/favicon.png'
		,1
		,1
		,1
END
ELSE
BEGIN
	UPDATE Configuration_Website_Settings
	SET LogoUrl = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/Velocity/logo.svg'
		,FavIconURL = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Velocity/favicon.png'
	WHERE IdWebsite = 434
END
GO
