UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePresentationBuilder', 'true')
WHERE IdAccountGroup = 618
GO
