UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConsultantDisplayOnCustomersManager', 'true')
WHERE IdAccountGroup = 434
GO