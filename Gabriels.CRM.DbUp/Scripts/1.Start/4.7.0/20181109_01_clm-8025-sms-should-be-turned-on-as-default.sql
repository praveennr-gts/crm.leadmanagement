IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'InstagramUrl'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD InstagramUrl [varchar] (500) DEFAULT NULL
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'FacebookUrl'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD FacebookUrl [varchar] (500) DEFAULT NULL
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'TwitterUrl'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD TwitterUrl [varchar] (500) DEFAULT NULL
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'LinkedInUrl'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD LinkedInUrl [varchar] (500) DEFAULT NULL
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'DefaultNotificationPreference'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD DefaultNotificationPreference INT DEFAULT NULL
END
GO

UPDATE Configuration_Website_Settings
SET InstagramUrl = 'https://www.instagram.com/KuperSIR/'
	,FacebookUrl = 'http://www.facebook.com/KuperSIR/'
	,TwitterUrl = 'http://www.twitter.com/KuperSIR/'
	,LinkedInUrl = 'http://www.linkedin.com/company/kuper-sothebys-international-realty/'
WHERE Idwebsite = 452
GO

UPDATE Configuration_Website_Settings
SET InstagramUrl = 'https://www.instagram.com/bhhsnj/'
	,FacebookUrl = 'https://www.facebook.com/BHHSNJ/'
	,TwitterUrl = 'https://twitter.com/BHHSNJ'
	,LinkedInUrl = 'https://www.linkedin.com/company/bhhsnj'
WHERE Idwebsite = 514
GO

UPDATE Configuration_Website_Settings
SET InstagramUrl = 'https://www.instagram.com/goldengatesir'
	,FacebookUrl = 'https://www.facebook.com/goldengatesothebysrealty'
	,TwitterUrl = 'https://twitter.com/goldengatesir'
	,LinkedInUrl = 'https://www.linkedin.com/company/324415'
WHERE Idwebsite = 561
GO

UPDATE Configuration_Website_Settings
SET defaultnotificationpreference = 3
WHERE Idwebsite = 279
GO

