UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingTemplateGeneration','false')
WHERE IdAccountGroup = 526