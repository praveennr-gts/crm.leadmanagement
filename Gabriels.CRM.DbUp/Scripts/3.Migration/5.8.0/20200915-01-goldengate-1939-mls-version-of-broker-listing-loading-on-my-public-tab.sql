UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableOnlyBrokerListingsForCompanyListings', 'true')
WHERE IdAccountGroup = 10 AND IdAccount = 83246
GO