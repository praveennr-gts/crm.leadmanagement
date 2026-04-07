SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetSubscriptionId] @IdAppuser INT
	,@IdAgent VARCHAR(300) = NULL
AS
BEGIN
	SELECT SubscriptionId
	FROM Payments_Logs WITH (NOLOCK)
	WHERE IdAppUser = @IdAppuser
		AND IdAgent = @IdAgent
		AND IdPaymentType IN (
			15
			,16
			)
		AND PaymentStatus = 'paid'
		AND CONVERT(VARCHAR(10), SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSubscriptionId
	TO [crm]