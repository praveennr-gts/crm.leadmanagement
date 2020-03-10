UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePropertyMarketingEditableLinks', 'true')
WHERE IdAccountGroup = 526
GO
