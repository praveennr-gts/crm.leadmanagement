UPDATE Configuration_Feature
SET [Configuration] = JSON_MODIFY([Configuration], '$.enablePocketListing', 'true')
WHERE 
	IdAccountGroup = 170
	AND IdAccount = 0
GO