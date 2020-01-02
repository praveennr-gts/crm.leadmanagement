UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingEnhancement', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingWorkflow', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePropertyWebsite', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePrintMarketing', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableEmailMarketing', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingNotes', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 3336
GO
