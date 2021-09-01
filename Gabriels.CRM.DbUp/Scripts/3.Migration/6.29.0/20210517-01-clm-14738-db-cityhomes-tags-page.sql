UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCompanyRelatedTags', 'true')
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCompanyRelatedTags', 'false')
WHERE IdAccountGroup = 618
GO