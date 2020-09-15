UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableRegionalClientsForListings', 'true')
WHERE IdAccountGroup = 170 AND IdAccount = 0
GO