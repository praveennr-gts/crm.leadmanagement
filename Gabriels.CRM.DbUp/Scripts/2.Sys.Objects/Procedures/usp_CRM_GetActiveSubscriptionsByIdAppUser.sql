SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

---EXEC usp_CRM_GetActiveSubscriptionsByIdAppUser @IdAppUser = 8976

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetActiveSubscriptionsByIdAppUser @IdAppUser INT

AS
BEGIN

SELECT a.*
	FROM Payments_Logs a
	INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
	WHERE IdAppUser = @IdAppUser
		AND (PaymentStatus = 'paid' OR (PaymentStatus = 'Cancelled' AND SubscriptionEndDate > GETDATE()))
		AND b.IsRecurring = 1
		
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetActiveSubscriptionsByIdAppUser
	TO [crm]