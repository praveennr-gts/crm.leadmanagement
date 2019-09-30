UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableRememberLoginCredentials', 'true')
WHERE IdAccountGroup = 170 AND IdAccount = 170
GO