UPDATE Configuration_PaymentTypes
SET PaymentType = 'MonthlyBrokerAgentWebsite'
	,DisplayName = 'Monthly Broker Agent Website'
	,Cost = '50.00'
	,StripePriceId = 'price_1TAPUXESdEyRtJkzhhV92wrZ'
WHERE PaymentType = 'BrokerAgentWebsite'
GO

UPDATE Configuration_PaymentTypes
SET PaymentType = 'AnnualBrokerAgentWebsite'
	,DisplayName = 'Annual Broker Agent Website'
	,Cost = '500.00'
	,StripePriceId = 'price_1TAPYyESdEyRtJkzL4bJ9zMp'
WHERE PaymentType = 'BrokerTeamWebsite'
GO

INSERT INTO Configuration_PaymentTypes (
	IdPaymentType
	,PaymentType
	,DisplayName
	,Cost
	,IsRecurring
	,StripePriceId
	)
SELECT 17
	,'BrokerAgentWebsiteSSLCertificate'
	,'SSL Certificate'
	,'15.00'
	,1
	,'price_1TAPbTESdEyRtJkz0APUvQrL'
GO
