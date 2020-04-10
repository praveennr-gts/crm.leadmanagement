UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration],'enableReSourceSync','enableSyncWithResource')

GO

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration],'enableAutoReSourceSync','enableAutoSyncWithResource')

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSyncWithResource', 'true')
WHERE IdAccountGroup =526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAutoSyncWithResource', 'true')
WHERE IdAccountGroup =526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSyncWithResource', 'false')
WHERE IdAccountGroup <>526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAutoSyncWithResource', 'false')
WHERE IdAccountGroup <>526 
