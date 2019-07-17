UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMandatoryDREField', 'true')
WHERE IdAccountGroup = 526
GO