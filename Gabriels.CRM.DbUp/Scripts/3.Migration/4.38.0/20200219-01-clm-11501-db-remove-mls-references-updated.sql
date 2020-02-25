UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMLSReferences', 'false')
WHERE IdAccountGroup =526

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMLSReferences', 'true')
WHERE IdAccountGroup <>526
