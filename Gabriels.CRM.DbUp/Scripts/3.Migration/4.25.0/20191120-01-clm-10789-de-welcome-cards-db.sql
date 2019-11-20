UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableWelcomeCards', 'true')
WHERE IdAccountGroup = 526

GO

UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableWelcomeCards', 'false')
WHERE IdAccountGroup <> 526
