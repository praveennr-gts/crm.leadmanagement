UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSocialMediaMarketing', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 82328
GO
