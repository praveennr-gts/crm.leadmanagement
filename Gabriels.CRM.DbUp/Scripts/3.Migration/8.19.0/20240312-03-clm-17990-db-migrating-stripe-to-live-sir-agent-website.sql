

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'pk_live_51OWKGRESdEyRtJkzjsCCuj5XlJoVRmZYuObnPMyfdU8oO8nA7qo5KLRzIqEbBCQoG18Sjce4Q9DbqtF3ucgpvAmr00CZOTK3DO'
WHERE VariableName = 'StripePublishableApiKeyAgentWebsite'

UPDATE Configuration_EnvironmentVariable
SET VariableValue = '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'
WHERE VariableName = 'StripeSecretApiKeyAgentWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmllU3M1S6Wd2'
	,StripePriceId = 'price_1OmZBaESdEyRtJkzBqgdoq3p'
WHERE PaymentType = 'AgentWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmjAPd4Ih6ILG'
	,StripePriceId = 'price_1OmZAGESdEyRtJkz6WPMm5ji'
WHERE PaymentType = 'AgentWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmlbIhXcVOitr'
	,StripePriceId = 'price_1OmZC7ESdEyRtJkzkUe3K4a0'
WHERE PaymentType = 'MonthlyAgentWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PbmkVlVV6H5Kpq'
	,StripePriceId = 'price_1OmZB9ESdEyRtJkztuQKVere'
WHERE PaymentType = 'AnnualAgentWebsite'

