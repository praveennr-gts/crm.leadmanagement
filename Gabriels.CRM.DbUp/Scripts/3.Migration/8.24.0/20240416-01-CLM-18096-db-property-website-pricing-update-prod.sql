UPDATE Configuration_PaymentTypes
SET Cost = 7.00
	,StripePriceId = 'price_1P6AcVESdEyRtJkzFAmgnNrk'
WHERE PaymentType = 'MonthlyPropertyWebsite'
GO

UPDATE Configuration_PaymentTypes
SET Cost = 28.00
	,StripePriceId = 'price_1P6AdPESdEyRtJkztW7zUHaO'
WHERE PaymentType = 'AnnualPropertyWebsite'
GO


