DELETE
FROM Configuration_EnvironmentVariable
WHERE VariableName IN (
		'StripeCustomDomainPriceId'
		,'StripeSubscriptionAnuallyPropertyWebsitePriceId'
		,'StripeSubscriptionMonthlyPropertyWebsitePriceId'
		)
GO

