SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateSubscriptionEndDate] @SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	DECLARE @IdPropertyWebsite INT

	SELECT @IdPropertyWebsite = IdPropertyWebsite
	FROM PropertyWebsiteRequest WITH (NOLOCK)
	WHERE SubscriptionId = @SubscriptionId

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId
		AND PaymentStatus = 'paid'

	IF (
			ISNULL(@IdPropertyWebsite, '') <> ''
			OR @IdPropertyWebsite IS NOT NULL
			)
	BEGIN
		UPDATE Listing_PropertyWebsite
		SET DateExpired = @SubscriptionEndDate
		WHERE IdPropertyWebsite = @IdPropertyWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateSubscriptionEndDate
	TO [crm]