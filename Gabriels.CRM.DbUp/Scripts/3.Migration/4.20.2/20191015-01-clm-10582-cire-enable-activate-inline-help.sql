UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConfluenceHelp', 'true')
WHERE IdAccountGroup = 170
	AND idaccount = 170