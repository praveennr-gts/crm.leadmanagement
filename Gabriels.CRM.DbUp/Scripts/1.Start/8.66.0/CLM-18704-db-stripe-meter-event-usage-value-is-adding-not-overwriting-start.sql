IF OBJECT_ID(N'BrokerWebsite_StripeActiveCount', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_StripeActiveCount (
		IdAppuser INT
		,IdPaymentType INT
		,ActiveCount INT
		,DateCreated DATETIME
		)
END
GO