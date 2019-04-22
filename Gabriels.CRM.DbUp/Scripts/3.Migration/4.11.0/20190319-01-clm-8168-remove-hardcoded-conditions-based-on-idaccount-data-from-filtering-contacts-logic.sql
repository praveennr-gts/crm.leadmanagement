UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowBrokerAccessAgentContacts', 'false')
WHERE (
		IdAccountGroup = 10
		AND IdAccount = 4033
		)
	OR (
		IdAccountGroup = 530
		AND IdAccount = 1
		)
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'allowAgentAccessBrokerContacts', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 4246
GO
