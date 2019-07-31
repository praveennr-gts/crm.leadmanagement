IF DB_NAME() = 'CRM_DEV'
BEGIN
	IF NOT EXISTS (SELECT * FROM Configuration_Website_Domains WHERE IdWebsite = 598 AND WebsiteUrl = 'bethwolff.crm-dev.gabriels.net')
		INSERT INTO Configuration_Website_Domains (
			IdWebsite
			,WebsiteUrl
			)
		SELECT 598
			,'bethwolff.crm-dev.gabriels.net'
END
ELSE IF DB_NAME() = 'CRM'
BEGIN
	IF NOT EXISTS (SELECT * FROM Configuration_Website_Domains WHERE IdWebsite = 598 AND WebsiteUrl = 'bethwolff.crm.gabriels.net')
		INSERT INTO Configuration_Website_Domains (
			IdWebsite
			,WebsiteUrl
			)
		SELECT 598
			,'bethwolff.crm.gabriels.net'
END
