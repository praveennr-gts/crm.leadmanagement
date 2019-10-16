UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSSOFromVelocityToAdminTool', 'false')
WHERE IdAccountGroup != 526

UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSSOFromVelocityToAdminTool', 'true')
WHERE IdAccountGroup = 526

