UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMarketingTemplatesAutoSave', 'true')
WHERE IdAccountGroup = 526

Go

UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMarketingTemplatesAutoSave', 'false')
WHERE IdAccountGroup <> 526