IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactBulkSyncTVP')
CREATE TYPE [dbo].[ContactBulkSyncTVP] AS TABLE(
	[IdContact] INT,
	[ExternalSyncId] VARCHAR(200),
	[SyncProviderType] INT

)

GO

IF OBJECT_ID('Configuration_SyncProviderType') IS NULL
BEGIN

CREATE TABLE Configuration_SyncProviderType(SyncProviderType INT PRIMARY KEY,ProviderName VARCHAR(100))

Insert INTO Configuration_SyncProviderType(SyncProviderType,ProviderName)
Select 1,'Exchange Sync'
UNION
Select 2,'Goolge Sync'
UNION
Select 3,'Exchange Server Sync'
UNION
Select 4,'ReSource Sync'


ALTER TABLE Contact_ExternalSync ADD CONSTRAINT FK_Contact_ExternalSync FOREIGN KEY (SyncProviderType) REFERENCES Configuration_SyncProviderType (SyncProviderType)


END

GO
