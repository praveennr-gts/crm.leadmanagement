UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'pk_test_51HpJ2yBUmBAZBIgtWXEkix31IRG7e7D40fIJT98femDelisnuC37LNj8NZdI0AHSkUyDOB1uZlTsv199iG7sWTED00jrBoJLhG'
WHERE VariableName = 'StripePublishableApiKey'

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'sk_test_51HpJ2yBUmBAZBIgtJ5W0hdIJfzNWY5umo6WcPIyWcFjC3a50lc7b4hVkzitivywLy7ysBDnEScp07MvefW2ikNs600BDb1PwAd'
WHERE VariableName = 'StripeSecretApiKey'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEj4ETHlFRjWn'
	,StripePriceId = 'price_1OMsGPBUmBAZBIgtRW6Tnp08'
WHERE PaymentType = 'PropertyWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBF20AW6fuwS6z'
	,StripePriceId = 'price_1OMsYZBUmBAZBIgtg4e1gKbg'
WHERE PaymentType = 'PropertyWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEHCOp2iRZOGf'
	,StripePriceId = 'price_1OMrodBUmBAZBIgtH4qsYidI'
WHERE PaymentType = 'MonthlyPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEJ4heg87b8MF'
	,StripePriceId = 'price_1OMrqjBUmBAZBIgtHSt5QIi0'
WHERE PaymentType = 'AnnualPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEF56xXiT71DH'
	,StripePriceId = 'price_1OMrnGBUmBAZBIgtuXH0lOv3'
WHERE PaymentType = 'AgentWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PVPK6yYFRXyYhd'
	,StripePriceId = 'price_1OgOVQBUmBAZBIgtIZmOCIMP'
WHERE PaymentType = 'AgentWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBE1MY5Sa5mYxS'
	,StripePriceId = 'price_1OMrZTBUmBAZBIgtOCr7TI0U'
WHERE PaymentType = 'MonthlyAgentWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEDTwcz5wVRZO'
	,StripePriceId = 'price_1OMrlHBUmBAZBIgtRWSUs48n'
WHERE PaymentType = 'AnnualAgentWebsite'