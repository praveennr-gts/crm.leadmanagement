IF DB_NAME() = 'CRM_DEV'
BEGIN
	INSERT INTO Configuration_Website_Domains (
		IdWebsite
		,WebsiteUrl
		)
	SELECT 598
		,'bethwolff.crm-dev.gabriels.net'
END
ELSE
BEGIN
	INSERT INTO Configuration_Website_Domains (
		IdWebsite
		,WebsiteUrl
		)
	SELECT 598
		,'bethwolff.crm.gabriels.net'
END
