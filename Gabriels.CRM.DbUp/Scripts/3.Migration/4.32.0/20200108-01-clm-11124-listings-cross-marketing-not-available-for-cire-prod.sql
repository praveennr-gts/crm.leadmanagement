UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCrossMarketing', 'true')
WHERE IdAccountGroup = 170