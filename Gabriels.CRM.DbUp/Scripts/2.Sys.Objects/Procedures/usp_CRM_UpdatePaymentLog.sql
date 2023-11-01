SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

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
		,@IdListing VARCHAR(300)
		,@IdNotificationType INT
		,@IdPaymentType INT
		,@IdAppUserContext INT
		,@HasFullVelocitySubscription BIT = 0

	UPDATE p
	SET p.InvoiceId = ISNULL(@InvoiceId, p.InvoiceId)
		,p.InvoiceStatus = ISNULL(@InvoiceStatus, p.InvoiceStatus)
		,p.SubscriptionId = CASE 
			WHEN PaymentType IN (
					'MonthlyAgentWebsite'
					,'FullVelocity'
					,'MonthlyPropertyWebsite'
					,'AnnualPropertyWebsite'
					,'AnnualAgentWebsite'
					)
				THEN ISNULL(@SubscriptionId, p.SubscriptionId)
			ELSE NULL
			END
		,p.PaymentStatus = ISNULL(@PaymentStatus, p.PaymentStatus)
		,p.AdditionalInfo = ISNULL(@AdditionalInfo, p.AdditionalInfo)
		,p.DateUpdated = GETDATE()
		,p.SubscriptionEndDate = CASE 
			WHEN PaymentType IN (
					'MonthlyAgentWebsite'
					,'FullVelocity'
					,'MonthlyPropertyWebsite'
					,'AnnualPropertyWebsite'
					,'AnnualAgentWebsite'
					)
				THEN ISNULL(@SubscriptionEndDate, p.SubscriptionEndDate)
			ELSE NULL
			END
	FROM Payments_Logs p
	INNER JOIN Configuration_PaymentTypes c ON c.IdPaymentType = p.IdPaymentType
	WHERE p.StripeSessionId = @StripeSessionId

	IF @PaymentStatus = 'paid'
	BEGIN
		SELECT @IdAppUser = A.IdAppUser
			,@IdRole = E.IdRole
			,@IdPaymentType = B.IdPaymentType
			,@IdListing = ISNULL(IdListing, '')
		FROM Payments_Logs A WITH (NOLOCK)
		INNER JOIN Configuration_PaymentTypes B WITH (NOLOCK) ON A.IdPaymentType = B.IdPaymentType
		LEFT JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON A.IdAppUser = C.IdAppUser
			AND C.DefaultContext = 1
		LEFT JOIN Cache_ParentAccounts D WITH (NOLOCK) ON C.IdAccountGroup = D.IdAccountGroup
			AND C.IdAccount = D.IdAccount
		LEFT JOIN Configuration_Website_PaymentTypes E WITH (NOLOCK) ON E.IdWebsite = D.IdWebsite
			AND E.IdPaymentType = A.IdPaymentType
		WHERE StripeSessionId = @StripeSessionId
			AND B.PaymentType NOT IN (
				'AgentWebsiteCustomDomain'
				,'SSLCertificate'
				,'PropertyWebsiteCustomDomain'
				)

		UPDATE PropertyWebsiteRequest
		SET ProcessStatus = 0
		WHERE StripeSessionId = @StripeSessionId
			AND ProcessStatus = - 2

		UPDATE Listing_PropertyWebsite
		SET ProcessStatus = 0
		WHERE IdListing = @IdListing
			AND ProcessStatus = - 2

		UPDATE Payments_Logs
		SET SubscriptionEndDate = DATEADD(YY, 1, Datecreated)
		WHERE StripeSessionId = @StripeSessionId
			AND ISNULL(SubscriptionEndDate, '') = ''
			AND IdPaymentType IN (
				7
				,8
				,10
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs
				WHERE IdAppUser = @IdAppUser
					AND IdPaymentType = 4
					AND PaymentStatus = 'paid'
					AND SubscriptionEndDate > GETDATE()
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles c ON b.IdRole = c.IdRole
				WHERE a.IdAppUser = @IdAppUser
					AND c.RoleName = 'FullVelocitySubscriptionAgent'
				)
		BEGIN
			SET @HasFullVelocitySubscription = 1
		END

		IF ISNULL(@IdRole, 0) <> 0
			AND @HasFullVelocitySubscription <> 1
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

		IF @IdPaymentType IN (
				2
				,9
				)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Agent Website Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Agent Website Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END

		IF @IdPaymentType IN (
				5
				,6
				)
			AND ISNULL(@IdListing, '') = ''
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END

		IF @IdPaymentType = 4
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_UINotification
					WHERE IdWebsite = 680
					)
			BEGIN
				DECLARE @IdUINotificationType IntTVP

				INSERT INTO @IdUINotificationType
				SELECT IdUINotificationType
				FROM Configuration_UINotification
				WHERE IdWebsite = 680
					AND IsDefaultNotification = 1

				EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
					,@IdUINotificationType = @IdUINotificationType
			END

			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Velocity CRM Welcome'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @StripeSessionId
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'Velocity CRM WelCome'
		END

		IF @IdPaymentType IN (
				5
				,6
				)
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