UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowGoogleSync', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeSync', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeServerSync', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 82278
GO