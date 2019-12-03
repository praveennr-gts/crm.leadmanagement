--GGSIR feature flag enableGenerateTemplateForOfflineListings
UPDATE 
	Configuration_Feature
SET
	Configuration = dbo.[fn_UpdateConfiguration](
		Configuration,
		'enableGenerateTemplateForOfflineListings',
		'true'
	)
WHERE
	IdAccount = 83246

--GGSIR add sold listing section list https://workflow.gabriels.net/browse/GOLDENGATE-1338
UPDATE EmailTemplate SET ListingSectionList = 'Listings,Sold'
WHERE IdAccountGroup = 10 AND IdAccount = 83246 AND IdEmailTemplateType = 10