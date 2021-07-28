SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC usp_CRM_CancelSubscription @SubscriptionId = 'subscriptionidtest', @PaymentStatus = 'canceled',
--@SubscriptionEndDate = '2021-07-28 08:23:34.087'

CREATE
	OR

ALTER PROCEDURE usp_CRM_CancelSubscription @SubscriptionId VARCHAR(100)
,@PaymentStatus VARCHAR(100) = NULL
,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId
		
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelSubscription
	TO [crm]