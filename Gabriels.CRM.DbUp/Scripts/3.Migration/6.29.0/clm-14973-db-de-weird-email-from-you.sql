UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCrossMarketing', 'false')
WHERE IdAccountGroup = 526
GO