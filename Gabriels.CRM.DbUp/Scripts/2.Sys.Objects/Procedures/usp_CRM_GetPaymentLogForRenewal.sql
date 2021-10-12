SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE usp_CRM_GetPaymentLogForRenewal
AS
BEGIN
	SELECT IdPayment
		,IdAppUser
		,IdPaymentType
		,StripeSessionId
		,SubscriptionId
		,PaymentStatus
		,SubscriptionEndDate
	FROM Payments_Logs a
	WHERE CONVERT(DATE, SubscriptionEndDate) = CONVERT(DATE, GETDATE())
		AND IdPaymentType IN (
			2
			,4
			)
		AND PaymentStatus = 'Paid'
	
	UNION
	
	SELECT a.IdPayment
		,IdAppUser
		,IdPaymentType
		,StripeSessionId
		,SubscriptionId
		,PaymentStatus
		,SubscriptionEndDate
	FROM Payments_Logs a
	INNER JOIN SubscriptionRenewal_Log b ON a.IdPayment = b.IdPayment
	WHERE b.NoOfAttempt <= 2
		AND IdPaymentType IN (
			2
			,4
			)
		AND PaymentStatus = 'Paid'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogForRenewal
	TO [crm]