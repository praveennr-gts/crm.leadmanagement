UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDisplayDefaultWorkflows', 'true')
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDisplayDefaultWorkflows', 'false')
WHERE IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDisplayDefaultWorkflows', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE DripMarketingWorkflow
SET Active = 'N'
WHERE IdAccountGroup = 526
	AND Active = 'Y'
GO