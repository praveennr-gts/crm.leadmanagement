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
		,StripeEventName
		)
	SELECT 15
		,'BrokerAgentWebsite'
		,'Broker Agent Website'
		,35.00
		,1
		,'price_1Q0Mo4BUmBAZBIgtjL3ABumZ'
		,'broker_agent_websites'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PaymentTypes
		WHERE PaymentType = 'BrokerTeamWebsite'
		)
BEGIN
	INSERT INTO Configuration_PaymentTypes (
		IdPaymentType
		,PaymentType
		,DisplayName
		,Cost
		,IsRecurring
		,StripePriceId
		,StripeEventName
		)
	SELECT 16
		,'BrokerTeamWebsite'
		,'Broker Team Website'
		,35.00
		,1
		,'price_1Q0MpABUmBAZBIgtE56aphP1'
		,'broker_team_websites'
END
GO

SET IDENTITY_INSERT Configuration_PaymentTypes OFF;
