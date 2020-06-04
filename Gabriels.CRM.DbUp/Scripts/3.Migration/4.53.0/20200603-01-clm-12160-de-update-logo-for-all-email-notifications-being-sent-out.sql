UPDATE Configuration_Feature
SET TemplateHeaderLogo = 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/elliman.png'
WHERE IdAccountGroup = 526
	AND IdAccount = 0

UPDATE EmailTemplate
SET Body = REPLACE(Body, 'http://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/elliman_logo.png', 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/elliman.png')
WHERE IdAccountGroup = 526
	AND Active = 'Y'
	AND IdEmailTemplateType != 25
	AND Body LIKE '%http://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/elliman_logo.png%'

UPDATE EmailTemplate
SET Body = REPLACE(Body, 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/DouglasElliman/daily-quicklook-logo.png', 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/elliman.png')
WHERE IdAccountGroup = 526
	AND Active = 'Y'
	AND IdEmailTemplateType != 25
	AND Body LIKE '%https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/DouglasElliman/daily-quicklook-logo.png%'

UPDATE EmailTemplate
SET Body = REPLACE(Body, 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/DouglasElliman/DE_Dark_logo.png', 'https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/dark/elliman.png')
WHERE IdAccountGroup = 526
GO

	AND Active = 'Y'
	AND IdEmailTemplateType != 25
	AND Body LIKE '%https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/DouglasElliman/DE_Dark_logo.png%'