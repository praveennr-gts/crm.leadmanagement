UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableNewReducedOpenHousesAlertType', 'false')
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableNewReducedOpenHousesAlertType', 'true')
WHERE IdAccountGroup = 605
GO