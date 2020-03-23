UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableReSourceSync', 'true')
WHERE IdAccountGroup =526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAutoReSourceSync', 'true')
WHERE IdAccountGroup =526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableReSourceSync', 'false')
WHERE IdAccountGroup <>526 

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAutoReSourceSync', 'false')
WHERE IdAccountGroup <>526 

