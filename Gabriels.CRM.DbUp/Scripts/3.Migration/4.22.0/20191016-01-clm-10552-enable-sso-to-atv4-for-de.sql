UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSO', 'true')
WHERE IdAccountGroup = 526

