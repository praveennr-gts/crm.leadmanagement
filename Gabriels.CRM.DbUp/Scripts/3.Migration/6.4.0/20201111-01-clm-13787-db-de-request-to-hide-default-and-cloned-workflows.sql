UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDisplayDefaultWorkflows', 'false')
WHERE IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDisplayDefaultWorkflows', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

DELETE
FROM DripMarketingWorkflow
WHERE IdAccountGroup = 526
	AND IdCampaignType = 50
GO