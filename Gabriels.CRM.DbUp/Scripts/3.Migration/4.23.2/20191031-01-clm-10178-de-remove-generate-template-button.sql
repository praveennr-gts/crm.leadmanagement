UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingTemplateGeneration','true')
WHERE IdAccountGroup != 526