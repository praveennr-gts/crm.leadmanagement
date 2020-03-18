IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactBulkSyncTVP')
CREATE TYPE [dbo].[ContactBulkSyncTVP] AS TABLE(
	[IdContact] INT,
	[ExternalSyncId] VARCHAR(200),
	[SyncProviderType] INT

)