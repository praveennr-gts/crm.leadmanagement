SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE usp_CRM_GetPaymentLogById_ForRenewal @IdPayment INT
AS
BEGIN
	SELECT IdPayment
		,IdAppUser
		,IdPaymentType
		,StripeSessionId
		,SubscriptionId
		,PaymentStatus
		,SubscriptionEndDate
	FROM Payments_Logs
	WHERE IdPayment = @IdPayment
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogById_ForRenewal
	TO [crm]