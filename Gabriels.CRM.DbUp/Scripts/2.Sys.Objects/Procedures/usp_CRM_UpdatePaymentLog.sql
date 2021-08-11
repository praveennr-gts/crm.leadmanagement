SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_UpdatePaymentLog] @StripeSessionId='Stripetest',@SubscriptionId='subscriptionidtest',
--@PaymentStatus='paid',@SubscriptionEndDate='2021-07-27 08:16:08.283'

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdatePaymentLog] @StripeSessionId VARCHAR(100)
	,@InvoiceId VARCHAR(100) = NULL
	,@InvoiceStatus VARCHAR(100) = NULL
	,@SubscriptionId VARCHAR(100) = NULL
	,@PaymentStatus VARCHAR(100) = NULL
	,@AdditionalInfo VARCHAR(500) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	DECLARE @IdRole INT
		,@IdAppUser INT
		,@RoleName VARCHAR(200)
		,@IdListing VARCHAR(30)

	UPDATE Payments_Logs
	SET InvoiceId = ISNULL(@InvoiceId, InvoiceId)
		,InvoiceStatus = ISNULL(@InvoiceStatus, InvoiceStatus)
		,SubscriptionId = ISNULL(@SubscriptionId, SubscriptionId)
		,PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE StripeSessionId = @StripeSessionId

	SELECT @IdListing = ISNULL(IdListing, '')
	FROM Payments_Logs
	WHERE StripeSessionId = @StripeSessionId

	IF @PaymentStatus = 'paid'
	BEGIN
		SELECT @IdAppUser = IdAppUser
			,@IdRole = b.IdRole
		FROM Payments_Logs a
		INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
		WHERE StripeSessionId = @StripeSessionId

		UPDATE PropertyWebsiteRequest
		SET ProcessStatus = 0
		WHERE StripeSessionId = @StripeSessionId
			AND ProcessStatus = - 2

		UPDATE Listing_PropertyWebsite
		SET ProcessStatus = 0
		WHERE IdListing = @IdListing
			AND ProcessStatus = - 2

		IF ISNULL(@IdRole, 0) <> 0
		BEGIN
			SELECT @RoleName = RoleName
			FROM Roles
			WHERE IdRole = @IdRole

			UPDATE AppUser_Contexts
			SET Name = @RoleName
			WHERE IdAppUser = @IdAppUser
				AND IsDefault = 1

			UPDATE a
			SET a.IdRole = @IdRole
			FROM AppUser_Context_Roles a
			INNER JOIN AppUser_Contexts b ON a.IdAppUserContext = b.IdAppUserContext
			WHERE b.IdAppUser = @IdAppUser
				AND b.IsDefault = 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdatePaymentLog
	TO [crm]