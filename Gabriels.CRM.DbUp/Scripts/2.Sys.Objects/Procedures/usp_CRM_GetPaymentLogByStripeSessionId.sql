SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentLogByStripeSessionId @StripeSessionId VARCHAR(100)
AS
BEGIN
	SELECT *
	FROM Payments_Logs
	WHERE StripeSessionId = @StripeSessionId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogByStripeSessionId
	TO [crm]