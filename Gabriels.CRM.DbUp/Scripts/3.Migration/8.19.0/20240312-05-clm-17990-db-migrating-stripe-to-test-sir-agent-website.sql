

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'pk_test_51OWKGRESdEyRtJkzd3YwlVxGjezIDkaYXwD8o0hIAhOl8pPapbj79LldqhaN4wD4HH3alnTXiWYTgjlVF31eG57g0037V3RLk5'
WHERE VariableName = 'StripePublishableApiKeyAgentWebsite'

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'sk_test_51OWKGRESdEyRtJkzdDI3KuPD3BpBXrA51Huo3iePv7VJjPlR8yK3GjqddXMJA1AhpONuQ2Uy4RmVnOugMhvzbtIi00MvmqtjxG'
WHERE VariableName = 'StripeSecretApiKeyAgentWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYleTqqgH1B6Uy'
	,StripePriceId = 'price_1Oje7PESdEyRtJkzMVxSwnVi'
WHERE PaymentType = 'AgentWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYli6k53Hhqk7u'
	,StripePriceId = 'price_1OjeB4ESdEyRtJkzgne0kLU8'
WHERE PaymentType = 'AgentWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlZujNEWPQMEn'
	,StripePriceId = 'price_1Oje2dESdEyRtJkz2OWtkN3C'
WHERE PaymentType = 'MonthlyAgentWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlgUNwrfKF8Ef'
	,StripePriceId = 'price_1Oje9DESdEyRtJkzqxSNGQhp'
WHERE PaymentType = 'AnnualAgentWebsite'

