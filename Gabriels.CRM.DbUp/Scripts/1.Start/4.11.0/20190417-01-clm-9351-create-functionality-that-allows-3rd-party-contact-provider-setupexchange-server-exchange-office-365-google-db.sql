IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeSyncRefreshToken'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeSyncRefreshToken VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeSyncExpirationDate'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeSyncExpirationDate DATETIME
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncEnabled'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncEnabled BIT
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerEmail'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerEmail VARCHAR(200)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerLogin'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerLogin VARCHAR(200)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServer'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServer VARCHAR(200)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerPassword'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerPassword VARCHAR(200)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncIdCalendar'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncIdCalendar VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncCalendarLastModifiedToken'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncCalendarLastModifiedToken VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncCalendarLastSyncTimeStamp'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncCalendarLastSyncTimeStamp DATETIME
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncIdContactFolder'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncIdContactFolder VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncContactFolderLastModifiedToken'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncContactFolderLastModifiedToken VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncContactFolderLastSyncTimeStamp'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncContactFolderLastSyncTimeStamp DATETIME
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncSentMailFolderLastModifiedToken'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncSentMailFolderLastModifiedToken VARCHAR(500)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncSentMailFolderLastSyncTimeStamp'
		)
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncSentMailFolderLastSyncTimeStamp DATETIME
	
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LogFailedExchangeSync'
			AND COLUMN_NAME = 'SyncProviderType'
		)
Alter Table  LogFailedExchangeSync Add SyncProviderType INT

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'EnableCalendarSync'
		)
	Alter Table AppUser_ExchangeSync Add EnableCalendarSync BIT Default(1)
	
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'EnableEmailSync'
		)
	Alter Table AppUser_ExchangeSync Add EnableEmailSync BIT Default(1)
	
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'EnableContactSync'
		)
	Alter Table AppUser_ExchangeSync Add EnableContactSync BIT Default(1)