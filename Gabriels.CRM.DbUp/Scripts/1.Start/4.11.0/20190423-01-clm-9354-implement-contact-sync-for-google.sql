IF NOT EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'SyncGoogleContactDataTVP'
		)
	CREATE TYPE SyncGoogleContactDataTVP AS TABLE (
		[Action] VARCHAR(10)
		,[ExternalSyncId] VARCHAR(200)
		,[DateModified] DATETIME NULL
		,[Email] VARCHAR(200) NULL
		,[Phone] VARCHAR(100) NULL
		,[Name] VARCHAR(100) NULL
		,[IdContact] INT NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'GoogleSyncContactsLastSyncTimeStamp'
		)
	ALTER TABLE AppUser_GoogleSync ADD GoogleSyncContactsLastSyncTimeStamp DATETIME
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'EnableCalendarSync'
		)
	ALTER TABLE AppUser_GoogleSync ADD EnableCalendarSync BIT DEFAULT(1)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'EnableContactSync'
		)
	ALTER TABLE AppUser_GoogleSync ADD EnableContactSync BIT DEFAULT(1)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_GoogleSync'
			AND COLUMN_NAME = 'EnableEmailSync'
		)
	ALTER TABLE AppUser_GoogleSync ADD EnableEmailSync BIT DEFAULT(1)