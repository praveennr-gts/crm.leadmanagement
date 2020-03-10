UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableListingImpression', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 749
GO
