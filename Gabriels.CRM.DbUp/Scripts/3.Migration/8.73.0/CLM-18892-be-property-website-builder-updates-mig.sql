IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Development'
BEGIN
	UPDATE Configuration_PaymentTypes
	SET StripePriceId = 'price_1P6ARpBUmBAZBIgtMcMB2rVd'
		,Cost = '7.00'
	WHERE PaymentType = 'MonthlyPropertyWebsite'

	UPDATE Configuration_PaymentTypes
	SET StripePriceId = 'price_1P6AZ2BUmBAZBIgtsaSgfoVE'
		,Cost = '28.00'
	WHERE PaymentType = 'AnnualPropertyWebsite'
END
GO

IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Production'
BEGIN
	UPDATE Configuration_PaymentTypes
	SET StripePriceId = '7.00'
		,Cost = 'price_1P6AcVESdEyRtJkzFAmgnNrk'
	WHERE PaymentType = 'MonthlyPropertyWebsite'

	UPDATE Configuration_PaymentTypes
	SET StripePriceId = '28.00'
		,Cost = 'price_1P6AdPESdEyRtJkztW7zUHaO'
	WHERE PaymentType = 'AnnualPropertyWebsite'
END
GO

