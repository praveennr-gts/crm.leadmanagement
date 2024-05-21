IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE Listing_PropertyWebsite ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Listing_PropertyWebsite'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE Archive_Listing_PropertyWebsite ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE PropertyWebsiteRequest ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_PropertyWebsiteRequest'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE Archive_PropertyWebsiteRequest ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsite_Themes'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE PropertyWebsite_Themes ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyWebsites_Themes'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE Configuration_PropertyWebsites_Themes ADD PrimaryColor VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Expired_Listing_PropertyWebsite'
			AND COLUMN_NAME = 'PrimaryColor'
		)
BEGIN
	ALTER TABLE Expired_Listing_PropertyWebsite ADD PrimaryColor VARCHAR(200)
END
GO