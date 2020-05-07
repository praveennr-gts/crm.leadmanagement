IF NOT EXISTS (
		SELECT 1
		FROM configuration_feature
		WHERE IdAccountGroup = 598
			AND [Configuration] LIKE '%enablePropertyMarketingGifGenerator%'
		)
BEGIN
	UPDATE Configuration_Feature
	SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePropertyMarketingGifGenerator', 'true')
	WHERE idaccountgroup = 598
END