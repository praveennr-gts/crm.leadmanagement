UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowGoogleSync', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeSync', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeServerSync', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO