UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMatchedListingsFromRegionalClients', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 0

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMatchedBuyersFromOtherAgentsFromRegionalClients', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO
