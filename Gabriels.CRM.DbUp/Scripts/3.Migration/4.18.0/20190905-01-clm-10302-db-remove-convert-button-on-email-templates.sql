UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConvertTemplateButton', 'false')
Where IdAccountGroup=526
