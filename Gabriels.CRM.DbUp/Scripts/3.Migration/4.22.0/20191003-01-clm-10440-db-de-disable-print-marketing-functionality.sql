UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePrintMarketing', 'true')
WHERE IdAccountGroup != 526

UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePrintMarketing', 'false')
WHERE IdAccountGroup = 526

UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableEmailMarketing', 'true')
GO
