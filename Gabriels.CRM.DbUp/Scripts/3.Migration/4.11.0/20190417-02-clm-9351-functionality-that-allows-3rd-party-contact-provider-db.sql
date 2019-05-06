UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowExchangeSync', 'false')
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowExchangeServerSync', 'false')
GO
--ENABLE FOR GGSIR
UPDATE A SET Configuration = dbo.fn_UpdateConfiguration(Configuration,'allowGoogleSync','true')
FROM Configuration_Feature A WHERE IdAccountGroup = 10 and IdAccount = 83246

UPDATE A SET Configuration = dbo.fn_UpdateConfiguration(Configuration,'allowExchangeSync','true')
FROM Configuration_Feature A WHERE IdAccountGroup = 10 and IdAccount = 83246

UPDATE A SET Configuration = dbo.fn_UpdateConfiguration(Configuration,'allowExchangeServerSync','true')
FROM Configuration_Feature A WHERE IdAccountGroup = 10 and IdAccount = 83246

GO

ALTER TABLE [dbo].[AppUser_GoogleSync]

DROP CONSTRAINT [DF_AppUser_GoogleSync_GoogleSyncEnabled]
GO


	UPDATE AppUser_GoogleSync
	SET GoogleSyncEnabled = 1
	WHERE GoogleSyncEnabled = 'Y'


GO


	UPDATE AppUser_GoogleSync
	SET GoogleSyncEnabled = 0
	WHERE GoogleSyncEnabled = 'N'


GO

ALTER TABLE AppUser_GoogleSync

ALTER COLUMN GoogleSyncEnabled BIT
GO

ALTER TABLE [dbo].[AppUser_GoogleSync] ADD CONSTRAINT [DF_AppUser_GoogleSync_GoogleSyncEnabled] DEFAULT(0)
FOR [GoogleSyncEnabled]
GO

ALTER TABLE [dbo].[AppUser_ExchangeSync]

DROP CONSTRAINT [DF_Table_1_GoogleSyncEnabled]
GO


	UPDATE AppUser_ExchangeSync
	SET ExchangeSyncEnabled = 1
	WHERE ExchangeSyncEnabled = 'Y'


GO


	UPDATE AppUser_ExchangeSync
	SET ExchangeSyncEnabled = 0
	WHERE ExchangeSyncEnabled = 'N'

GO

ALTER TABLE AppUser_ExchangeSync

ALTER COLUMN ExchangeSyncEnabled BIT
GO

ALTER TABLE [dbo].[AppUser_ExchangeSync] ADD CONSTRAINT [DF_Table_1_GoogleSyncEnabled] DEFAULT(0)
FOR [ExchangeSyncEnabled]
GO
