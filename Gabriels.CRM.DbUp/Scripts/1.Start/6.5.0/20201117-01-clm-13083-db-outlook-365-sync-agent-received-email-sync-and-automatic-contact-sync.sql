IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeAutoSyncEnabled'
		)
BEGIN
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeAutoSyncEnabled BIT

	ALTER TABLE AppUser_ExchangeSync ADD CONSTRAINT DF_AppUser_ExchangeSync_ExchangeAutoSyncEnabled DEFAULT 0
	FOR ExchangeAutoSyncEnabled
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeSyncInboxLastModifiedToken'
		)
BEGIN
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeSyncInboxLastModifiedToken VARCHAR(MAX)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeSyncInboxLastSyncTimeStamp'
		)
BEGIN
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeSyncInboxLastSyncTimeStamp DATETIME
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncInboxLastModifiedToken'
		)
BEGIN
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncInboxLastModifiedToken VARCHAR(MAX)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_ExchangeSync'
			AND COLUMN_NAME = 'ExchangeServerSyncInboxLastSyncTimeStamp'
		)
BEGIN
	ALTER TABLE AppUser_ExchangeSync ADD ExchangeServerSyncInboxLastSyncTimeStamp DATETIME
END
GO

