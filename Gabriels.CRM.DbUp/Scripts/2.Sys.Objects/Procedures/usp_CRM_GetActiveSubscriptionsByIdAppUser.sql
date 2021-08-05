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
	SELECT b.DisplayName AS SubscriptionName
		,a.SubscriptionId
		,a.PaymentStatus
		,a.SubscriptionEndDate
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
		AND b.PaymentType IN (
			'AgentWebsite'
			,'FullVelocity'
			)
	
	UNION
	
	SELECT 'Agent Profile Free Account'
		,NULL
		,NULL
		,NULL
		,NULL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetActiveSubscriptionsByIdAppUser
	TO [crm]