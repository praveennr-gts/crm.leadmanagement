UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableServiceProvider', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingExpense', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePocketListing', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCrossMarketing', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDripMarketing', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO
