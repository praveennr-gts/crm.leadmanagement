SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_IsPaymentCompleted] @IdAppUser INT
AS
BEGIN

IF EXISTS (

SELECT TOP 1 1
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
		AND b.PaymentType IN ('MonthlyAgentWebsite','AnnualAgentWebsite')
		)
SELECT 1 AS IsPaymentCompleted
ELSE
SELECT 0 AS IsPaymentCompleted

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsite_IsPaymentCompleted
	TO [crm]