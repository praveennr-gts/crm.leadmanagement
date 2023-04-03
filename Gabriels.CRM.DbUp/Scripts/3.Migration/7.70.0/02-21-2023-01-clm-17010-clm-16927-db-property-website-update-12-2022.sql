DECLARE @PaymentType AS TABLE (
	PaymentType VARCHAR(30)
	,DisplayName VARCHAR(50)
	,Description VARCHAR(100)
	,IdRole INT
	,Cost DECIMAL
	,IsRecurring BIT
	,StripeProductId VARCHAR(100)
	)

INSERT INTO @PaymentType (
	PaymentType
	,DisplayName
	,Description
	,IdRole
	,Cost
	,IsRecurring
	,StripeProductId
	)
SELECT 'MonthlyPropertyWebsite'
	,'Monthly Property Website'
	,NULL
	,NULL
	,15
	,1
	,'prod_NTvbpK96MVBpsw'

UNION ALL

SELECT 'AnnualPropertyWebsite'
	,'Annually Property Website'
	,NULL
	,NULL
	,70
	,0
	,'prod_NTvbpK96MVBpsw'

UNION ALL

SELECT 'CustomDomain'
	,'Custom Domain'
	,NULL
	,NULL
	,15
	,0
	,'prod_NTvhHIq9huaTDg'

UNION ALL

SELECT 'SSLCertificate'
	,'SSL Certificate'
	,NULL
	,NULL
	,12
	,0
	,'prod_NTvj62yu2iRydk'

INSERT INTO Configuration_PaymentTypes (
	PaymentType
	,DisplayName
	,Description
	,IdRole
	,Cost
	,IsRecurring
	,StripeProductId
	)
SELECT a.PaymentType
	,a.DisplayName
	,NULL AS Description
	,a.IdRole
	,a.Cost
	,a.IsRecurring
	,a.StripeProductId
FROM @PaymentType a
LEFT JOIN Configuration_PaymentTypes b ON b.PaymentType = a.PaymentType
WHERE b.IdPaymentType IS NULL
GO

DECLARE @Config_EVariable AS TABLE (
	VariableName VARCHAR(50)
	,VariableValue VARCHAR(100)
	)

INSERT INTO @Config_EVariable (
	VariableName
	,VariableValue
	)
SELECT 'StripeCustomDomainPriceId'
	,'price_1MixqYBUmBAZBIgtysmgawoi'

UNION

SELECT 'StripeSSLCertificatePriceId'
	,'price_1MixrtBUmBAZBIgtp1ujRXRT'

UNION

SELECT 'StripeImageUrl'
	,'http://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/CityHomes/stripe/cityhome_payment.png'

INSERT INTO Configuration_EnvironmentVariable (
	VariableName
	,VariableValue
	)
SELECT a.VariableName
	,a.VariableValue
FROM @Config_EVariable a
LEFT JOIN Configuration_EnvironmentVariable b ON b.VariableName = a.VariableName
WHERE b.VariableName IS NULL
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePropertyWebsitePayment', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 680
GO