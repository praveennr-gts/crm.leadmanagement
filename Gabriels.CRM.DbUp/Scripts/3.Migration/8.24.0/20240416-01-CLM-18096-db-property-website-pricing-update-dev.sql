UPDATE Configuration_PaymentTypes
SET Cost = 7.00
	,StripePriceId = 'price_1P6ARpBUmBAZBIgtMcMB2rVd'
WHERE PaymentType = 'MonthlyPropertyWebsite'
GO

UPDATE Configuration_PaymentTypes
SET Cost = 28.00
	,StripePriceId = 'price_1P6AZ2BUmBAZBIgtsaSgfoVE'
WHERE PaymentType = 'AnnualPropertyWebsite'
GO


