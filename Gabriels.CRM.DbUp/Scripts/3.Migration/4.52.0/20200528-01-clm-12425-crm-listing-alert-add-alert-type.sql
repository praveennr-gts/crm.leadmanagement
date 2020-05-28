UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomAlertTypeForCampaignManager', 'false')
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomAlertTypeForCampaignManager', 'true')
WHERE IdAccountGroup = 605
GO