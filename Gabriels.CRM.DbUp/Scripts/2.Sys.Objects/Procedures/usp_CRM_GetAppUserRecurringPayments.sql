SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserRecurringPayments] @IdAppUser INT
AS
BEGIN
	SELECT IdPayment
		,a.IdPaymentType
	FROM Payments_Logs a
	INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
	WHERE IdAppUser = @IdAppUser
		AND (
			PaymentStatus = 'paid'
			OR (
				PaymentStatus = 'canceled'
				AND SubscriptionEndDate > GETDATE()
				)
			)
		AND b.IsRecurring = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserRecurringPayments
	TO [crm]