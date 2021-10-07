IF NOT EXISTS (SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'StripePublishableApiKey')
BEGIN
	INSERT INTO Configuration_EnvironmentVariable
	(
		VariableName, 
		VariableValue
	)
	VALUES
	(
		'StripePublishableApiKey', 
		'pk_test_51HpJ2yBUmBAZBIgtWXEkix31IRG7e7D40fIJT98femDelisnuC37LNj8NZdI0AHSkUyDOB1uZlTsv199iG7sWTED00jrBoJLhG'
	)
END
GO

IF NOT EXISTS (SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'StripeSecretApiKey')
BEGIN
	INSERT INTO Configuration_EnvironmentVariable
	(
		VariableName, 
		VariableValue
	)
	VALUES
	(
		'StripeSecretApiKey', 
		'sk_test_51HpJ2yBUmBAZBIgtJ5W0hdIJfzNWY5umo6WcPIyWcFjC3a50lc7b4hVkzitivywLy7ysBDnEScp07MvefW2ikNs600BDb1PwAd'
	)
END
GO

DELETE FROM Configuration_EnvironmentVariable WHERE VariableName = 'FullVelocityStripeSubscriptionPriceId'
GO

IF NOT EXISTS (SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'StripeSubscriptionFullVelocityPriceId')
BEGIN
	INSERT INTO Configuration_EnvironmentVariable
	(
		VariableName, 
		VariableValue
	)
	VALUES
	(
		'StripeSubscriptionFullVelocityPriceId', 
		'price_1J03zhBUmBAZBIgtZt8bDu9K'
	)
END
GO

IF NOT EXISTS (SELECT * FROM Configuration_EnvironmentVariable WHERE VariableName = 'StripeSubscriptionAgentWebsitePriceId')
BEGIN
	INSERT INTO Configuration_EnvironmentVariable
	(
		VariableName, 
		VariableValue
	)
	VALUES
	(
		'StripeSubscriptionAgentWebsitePriceId', 
		'price_1JhsJVBUmBAZBIgtcWyDqCle'
	)
END
GO