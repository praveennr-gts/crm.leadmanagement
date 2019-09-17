UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConfluenceHelp', 'true')
WHERE IdAccountGroup = 526
GO