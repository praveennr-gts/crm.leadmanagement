UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBE1MY5Sa5mYxS'
	,StripePriceId = 'price_1OMrZTBUmBAZBIgtOCr7TI0U'
WHERE PaymentType = 'MonthlyAgentWebsite'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEDTwcz5wVRZO'
	,StripePriceId = 'price_1OMrlHBUmBAZBIgtRWSUs48n'
WHERE PaymentType = 'AnnualAgentWebsite'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEF56xXiT71DH'
	,StripePriceId = 'price_1OMrnGBUmBAZBIgtuXH0lOv3'
WHERE PaymentType = 'AgentWebsiteCustomDomain'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEHCOp2iRZOGf '
	,StripePriceId = 'price_1OMrodBUmBAZBIgtH4qsYidI'
WHERE PaymentType = 'MonthlyPropertyWebsite'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEJ4heg87b8MF'
	,StripePriceId = 'price_1OMrqjBUmBAZBIgtHSt5QIi0'
WHERE PaymentType = 'AnnualPropertyWebsite'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBEj4ETHlFRjWn'
	,StripePriceId = 'price_1OMsGPBUmBAZBIgtRW6Tnp08'
WHERE PaymentType = 'PropertyWebsiteCustomDomain'
GO

UPDATE Configuration_PaymentTypes
SET StripeProductId = 'prod_PBF20AW6fuwS6z'
	,StripePriceId = 'price_1OMsYZBUmBAZBIgtg4e1gKbg'
WHERE PaymentType = 'SSLCertificate'
GO
