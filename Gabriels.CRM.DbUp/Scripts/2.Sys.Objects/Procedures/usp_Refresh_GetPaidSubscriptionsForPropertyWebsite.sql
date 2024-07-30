SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Refresh_GetPaidSubscriptionsForPropertyWebsite]
AS
BEGIN
	DECLARE @Last7Days DATETIME
		,@Next7Days DATETIME

	SET @Last7Days = (
			SELECT DATEADD(DAY, -7, GETDATE())
			)
	SET @Next7Days = (
			SELECT DATEADD(DAY, 7, GETDATE())
			)
			
	TRUNCATE TABLE PropertyWebsite_PaidSubscription			

	INSERT INTO PropertyWebsite_PaidSubscription (
		IdAppuser
		,IdListing
		,SubscriptionId
		,IdPaymentType
		,SubscriptionEndDate
		,DateCreated
		)
	SELECT DISTINCT IdAppuser
		,IdListing
		,SubscriptionId
		,IdPaymentType
		,SubscriptionEndDate
		,DateCreated
	FROM Payments_Logs a WITH (NOLOCK)
	WHERE a.PaymentStatus = 'paid'
		AND ISNULL(a.IdListing, '') <> ''
		AND ISNULL(a.SubscriptionId, '') <> ''
		AND IdPaymentType = 5
		AND CONVERT(VARCHAR(10), SubscriptionEndDate, 121) BETWEEN CONVERT(VARCHAR(10), @Last7Days, 121)
			AND CONVERT(VARCHAR(10), @Next7Days, 121)
	
	UNION
	
	SELECT DISTINCT IdAppuser
		,IdListing
		,SubscriptionId
		,IdPaymentType
		,SubscriptionEndDate
		,DateCreated
	FROM Payments_Logs a WITH (NOLOCK)
	WHERE a.PaymentStatus = 'paid'
		AND ISNULL(a.IdListing, '') <> ''
		AND ISNULL(a.SubscriptionId, '') <> ''
		AND IdPaymentType IN (
			6
			,8
			,10
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_GetPaidSubscriptionsForPropertyWebsite
	TO [crm]