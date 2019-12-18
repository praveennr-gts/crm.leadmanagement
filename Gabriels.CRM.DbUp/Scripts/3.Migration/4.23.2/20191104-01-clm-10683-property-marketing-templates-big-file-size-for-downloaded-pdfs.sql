UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableProofWaterMark', 'true')
WHERE IdAccountGroup = 526
GO