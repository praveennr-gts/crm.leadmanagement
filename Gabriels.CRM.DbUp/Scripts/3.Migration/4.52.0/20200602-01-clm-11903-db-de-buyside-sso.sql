UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableBuysideSSO', 'false')
WHERE IdAccountGroup =526 

GO