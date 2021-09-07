SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_UpdatePaymentLog] @StripeSessionId='Stripetest',@SubscriptionId='subscriptionidtest',
--@PaymentStatus='paid',@SubscriptionEndDate='2021-07-27 08:16:08.283'
CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdatePaymentLog] @StripeSessionId VARCHAR(100)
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
		,@IdNotificationType INT
		,@IdPaymentType INT
		,@IdAppUserContext INT

	UPDATE Payments_Logs
	SET InvoiceId = ISNULL(@InvoiceId, InvoiceId)
		,InvoiceStatus = ISNULL(@InvoiceStatus, InvoiceStatus)
		,SubscriptionId = ISNULL(@SubscriptionId, SubscriptionId)
		,PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE StripeSessionId = @StripeSessionId
	AND ISNULL(PaymentStatus,'') <> 'paid'

	SELECT @IdListing = ISNULL(IdListing, '')
	FROM Payments_Logs
	WHERE StripeSessionId = @StripeSessionId

	IF @PaymentStatus = 'paid'
	BEGIN
		SELECT @IdAppUser = IdAppUser
			,@IdRole = b.IdRole
			,@IdPaymentType = b.IdPaymentType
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

		SELECT @IdAppUserContext = IdAppUserContext
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppUser
			AND IsDefault = 1

		IF @IdPaymentType = 2
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Agent Website Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Agent Website Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END

		IF @IdPaymentType = 3
			AND ISNULL(@IdListing, '') = ''
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'the Free Account'
		END

		IF @IdPaymentType = 4
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'Velocity CRM'
		END

		IF @IdPaymentType = 3
			AND ISNULL(@IdListing, '') <> ''
		BEGIN
			DECLARE @PropertyWebsiteCount INT = 0

			SELECT @PropertyWebsiteCount = COUNT(*)
			FROM Payments_Logs
			WHERE IdAppUser = @IdAppUser
				AND ISNULL(IdListing, '') <> ''

			IF @PropertyWebsiteCount = 1
			BEGIN
				SELECT @IdNotificationType = IdNotificationType
				FROM NotificationType
				WHERE [Description] = 'Post Purchase Welcome Email - Property Website Notification'

				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
					,@Comments = 'Post Purchase Welcome Email - Property Website Notification'
					,@IdAppUserContext = @IdAppUserContext
					,@NotificationData = @IdListing
			END
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdatePaymentLog
	TO [crm]