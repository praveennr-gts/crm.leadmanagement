-- remove existing feature flag
DECLARE @Configuration VARCHAR(Max)
SET @Configuration = REPLACE(@Configuration, '"enableOnlyBrokerListingsForCompanyListings":false', '')
SET @Configuration = REPLACE(@Configuration, '"enableOnlyBrokerListingsForCompanyListings":true', '')

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableOnlyBrokerListings', 'true')
WHERE IdAccountGroup = 10 AND IdAccount = 83246
GO