UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'EnableMLSReferences', 'false')
WHERE IdAccountGroup =526