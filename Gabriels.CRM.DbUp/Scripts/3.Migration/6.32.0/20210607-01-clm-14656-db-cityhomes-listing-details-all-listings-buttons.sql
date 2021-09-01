UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableShowings', 'false')
WHERE IdAccountGroup = 618
