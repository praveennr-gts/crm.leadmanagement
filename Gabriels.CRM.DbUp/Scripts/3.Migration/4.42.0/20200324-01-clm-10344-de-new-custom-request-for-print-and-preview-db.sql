UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomPreviewForPrintTemplates', 'true')
WHERE IdAccountGroup = 526