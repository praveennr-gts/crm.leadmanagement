SET IDENTITY_INSERT Configuration_PaymentTypes ON;

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'BrokerAgentWebsite'
		)
BEGIN
	INSERT INTO Configuration_PaymentTypes (
		IdPaymentType
		,PaymentType
		,DisplayName
		,Cost
		,IsRecurring
		,StripePriceId
		)
	SELECT 15
		,'BrokerAgentWebsite'
		,'Broker Agent Website'
		,42.00
		,1
		,'price_1Q0Mo4BUmBAZBIgtjL3ABumZ'
END
GO

SET IDENTITY_INSERT Configuration_PaymentTypes OFF;
