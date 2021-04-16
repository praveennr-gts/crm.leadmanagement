UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableRemoveTags', 'false')
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableRemoveTags', 'true')
WHERE IdAccountGroup = 618
	AND IdAccount = 0
GO