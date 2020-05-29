UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePropertyMarketingImageUpload', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 948
GO