UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePrintMarketing', 'false')
WHERE IdAccountGroup = 526
GO
