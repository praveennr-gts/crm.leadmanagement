UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableRegionalClientsForListings', 'true')
WHERE IdAccountGroup = 170 AND IdAccount = 0
GO

UPDATE Configuration_Website_Settings
SET ListingsQueryAccountFilterType  = 2, PrivateListingsQueryAccountFilterType = 2
WHERE IdAccountGroup= 170 and IdAccount = 0 AND IdWebsite = 170
GO