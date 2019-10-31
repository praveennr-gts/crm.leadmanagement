UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConfluenceHelp', 'false')
WHERE IdAccountGroup = 526
GO