UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomTracking', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 83246
GO
