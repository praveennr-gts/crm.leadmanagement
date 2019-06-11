UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeSync', 'true')
WHERE IdAccountGroup = 562
	AND IdAccount = 564
GO
