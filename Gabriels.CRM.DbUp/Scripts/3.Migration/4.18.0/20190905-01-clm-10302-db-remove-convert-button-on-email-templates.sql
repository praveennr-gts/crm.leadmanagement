UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConvertTemplateButton', 'true')
Where IdAccountGroup=526
