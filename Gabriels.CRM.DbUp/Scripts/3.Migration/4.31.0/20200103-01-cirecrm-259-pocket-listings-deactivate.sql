UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePocketListing', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableCrossMarketing', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO
