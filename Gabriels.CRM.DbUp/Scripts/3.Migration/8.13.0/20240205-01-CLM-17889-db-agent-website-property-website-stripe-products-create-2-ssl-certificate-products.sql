UPDATE Configuration_PaymentTypes
SET PaymentType = 'PropertyWebsiteSSLCertificate'
WHERE IdPaymentType = 8
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'AgentWebsiteSSLCertificate'
		)
BEGIN
	INSERT INTO Configuration_PaymentTypes (
		PaymentType
		,DisplayName
		,Cost
		,IsRecurring
		,StripeProductId
		,StripePriceId
		)
	SELECT 'AgentWebsiteSSLCertificate'
		,'SSL Certificate'
		,15.00
		,0
		,'prod_PVPK6yYFRXyYhd'
		,'price_1OgOVQBUmBAZBIgtIZmOCIMP'
END
GO

