IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'IncludeMyListingInDailyQuickLook'
		)
	ALTER TABLE AppUser ADD IncludeMyListingInDailyQuickLook BIT DEFAULT(1)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DailyQuickLookEmailBody'
		)
	CREATE TABLE DailyQuickLookEmailBody (
		DateAdded DATETIME
		,IdAccountGroup INT
		,IdAccount INT
		,IdAccountHierarchy NVARCHAR(200)
		,Body VARCHAR(MAX)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'RemoveListingForDailyQuickLook'
		)
	CREATE TABLE RemoveListingForDailyQuickLook (
		DateAdded DATETIME
		,IdAccountGroup INT
		,IdAccount INT
		,AddedByIdAppUser INT
		,IdListing VARCHAR(50)
		,IsRemoved BIT
		,DateUpdated DATETIME
		,UpdatedByIdAppUser INT
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DailyLookupAccountsConfig'
		)
	CREATE TABLE DailyLookupAccountsConfig (
		IdAccount INT
		,IdAccountGroup INT
		,RegionName VARCHAR(200)
		)