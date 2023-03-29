SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [usp_CRM_GetPaymentLogByStripeSessionId] @StripeSessionId VARCHAR(100)
AS
IF EXISTS (
		SELECT TOP 1 1
		FROM Payments_Logs p
		JOIN Configuration_PaymentTypes c ON c.IdPaymentType = p.IdPaymentType
		WHERE p.StripeSessionId = @StripeSessionId
			AND c.PaymentType IN (
				'MonthlyPropertyWebsite'
				,'AnnualPropertyWebsite'
				)
		)
BEGIN
	SELECT *
	FROM Payments_Logs p
	JOIN Configuration_PaymentTypes c ON c.IdPaymentType = p.IdPaymentType
	WHERE p.StripeSessionId = @StripeSessionId
		AND c.PaymentType IN (
			'MonthlyPropertyWebsite'
			,'AnnualPropertyWebsite'
			)
END
ELSE
BEGIN
	SELECT *
	FROM Payments_Logs
	WHERE StripeSessionId = @StripeSessionId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogByStripeSessionId
	TO [crm]