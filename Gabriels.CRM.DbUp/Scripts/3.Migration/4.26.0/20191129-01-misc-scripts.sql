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