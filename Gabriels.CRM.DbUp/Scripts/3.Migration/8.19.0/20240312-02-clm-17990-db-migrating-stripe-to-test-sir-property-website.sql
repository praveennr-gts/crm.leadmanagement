

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'pk_test_51OWKGRESdEyRtJkzd3YwlVxGjezIDkaYXwD8o0hIAhOl8pPapbj79LldqhaN4wD4HH3alnTXiWYTgjlVF31eG57g0037V3RLk5'
WHERE VariableName = 'StripePublishableApiKeyPropertyWebsite'

UPDATE Configuration_EnvironmentVariable
SET VariableValue = 'sk_test_51OWKGRESdEyRtJkzdDI3KuPD3BpBXrA51Huo3iePv7VJjPlR8yK3GjqddXMJA1AhpONuQ2Uy4RmVnOugMhvzbtIi00MvmqtjxG'
WHERE VariableName = 'StripeSecretApiKeyPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlhH9F027LKok'
	,StripePriceId = 'price_1OjeAFESdEyRtJkzkwyziGLe'
WHERE PaymentType = 'PropertyWebsiteCustomDomain'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlfF2FQkTIMGd'
	,StripePriceId = 'price_1Oje8JESdEyRtJkzWgS4EE6F'
WHERE PaymentType = 'PropertyWebsiteSSLCertificate'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlbytzcJ6yuYI'
	,StripePriceId = 'price_1Oje3tESdEyRtJkzIUknNiwu'
WHERE PaymentType = 'MonthlyPropertyWebsite'

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PYlb3Zicu2KcWL'
	,StripePriceId = 'price_1Oje4gESdEyRtJkzfoROSHTE'
WHERE PaymentType = 'AnnualPropertyWebsite'

