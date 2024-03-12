

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'pk_live_51OWKGRESdEyRtJkzjsCCuj5XlJoVRmZYuObnPMyfdU8oO8nA7qo5KLRzIqEbBCQoG18Sjce4Q9DbqtF3ucgpvAmr00CZOTK3DO'
WHERE VariableName = 'StripePublishableApiKeyPropertyWebsite'

UPDATE Configuration_EnvironmentVariable
SET VariableValue = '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'
WHERE VariableName = 'StripeSecretApiKeyPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmkBIvBq6wXGL'
	,StripePriceId = 'price_1OmZAwESdEyRtJkzcSAhZVrp'
WHERE PaymentType = 'PropertyWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_Pbmk3xZWjzqe3e'
	,StripePriceId = 'price_1OmZBPESdEyRtJkzf7Ih9ctP'
WHERE PaymentType = 'PropertyWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmlhtWUZo1kSF'
	,StripePriceId = 'price_1OmZByESdEyRtJkzyqfLiHPc'
WHERE PaymentType = 'MonthlyPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_Pbml7u6uow8BQ2'
	,StripePriceId = 'price_1OmZBkESdEyRtJkzxPYr1DIv'
WHERE PaymentType = 'AnnualPropertyWebsite'

