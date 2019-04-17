UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowExchangeSync', 'false')
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowExchangeServerSync', 'false')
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

IF NOT EXISTS (
		SELECT *
		FROM Configuration_EnvironmentVariable
		WHERE VariableName = 'Office365SyncConfiguration'
		)
	INSERT INTO Configuration_EnvironmentVariable
	VALUES (
		'Office365SyncConfiguration'
		,'{ 	"auth_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/authorize", 	"token_uri": "https://login.microsoftonline.com/common/oauth2/v2.0/token", 	"client_secret": "{YbSh2WVRQHT:e/]_+Rq7:ZW^(C0)u:_UPjH)h;IwWG/Z[", 	"client_id": "c3495bd3-2400-4587-89c3-c55eb86ab03e", 	"scope": "openid+offline_access+https://outlook.office.com/Calendars.ReadWrite+https://outlook.office.com/Contacts.ReadWrite+https://outlook.office.com/Mail.Read",	"crm_oauth_path": "office365_oauth" }'
		)