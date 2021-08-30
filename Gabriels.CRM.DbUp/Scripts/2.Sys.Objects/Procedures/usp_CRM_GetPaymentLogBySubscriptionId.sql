SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

---EXEC usp_CRM_GetPaymentLogBySubscriptionId @SubscriptionId='subscriptionidtest'

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentLogBySubscriptionId @SubscriptionId VARCHAR(100)
AS
BEGIN
	SELECT *
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId 
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogBySubscriptionId
	TO [crm]