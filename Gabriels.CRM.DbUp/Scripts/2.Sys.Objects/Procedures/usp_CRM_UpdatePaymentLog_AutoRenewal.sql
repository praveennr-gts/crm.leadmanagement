SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_UpdatePaymentLog_AutoRenewal] @StripeSessionId='Stripetest',@SubscriptionId='subscriptionidtest',
--@PaymentStatus='paid',@SubscriptionEndDate='2021-07-27 08:16:08.283'

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_UpdatePaymentLog_AutoRenewal] @StripeSessionId VARCHAR(100)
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
		,@IdNotificationType INT
		,@IdPaymentType INT
		,@IdAppUserContext INT
		,@IdPayment INT
		,@NoOfAttempt INT
		,@IsAgentWebsiteActive BIT = 0
		,@IsFullVelocityActive BIT = 0

	SELECT @IdPayment = IdPayment
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId

	IF @PaymentStatus = 'paid'
	BEGIN
		UPDATE Payments_Logs
		SET InvoiceId = ISNULL(@InvoiceId, InvoiceId)
			,InvoiceStatus = ISNULL(@InvoiceStatus, InvoiceStatus)
			,SubscriptionId = ISNULL(@SubscriptionId, SubscriptionId)
			,PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
			,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
			,DateUpdated = GETDATE()
			,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
			,StripeSessionId = ISNULL(@StripeSessionId, StripeSessionId)
		WHERE SubscriptionId = @SubscriptionId

		DELETE
		FROM SubscriptionRenewal_Log
		WHERE IdPayment = @IdPayment
	END
	ELSE
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM SubscriptionRenewal_Log
				WHERE IdPayment = @IdPayment
				)
		BEGIN
			INSERT INTO SubscriptionRenewal_Log (
				IdPayment
				,NoOfAttempt
				)
			SELECT @IdPayment
				,0
		END
		ELSE
		BEGIN
			SELECT @NoOfAttempt = NoOfAttempt
			FROM SubscriptionRenewal_Log
			WHERE IdPayment = @IdPayment

			UPDATE SubscriptionRenewal_Log
			SET NoOfAttempt = NoOfAttempt + 1
			WHERE IdPayment = @IdPayment

			IF @NoOfAttempt >= 2
			BEGIN
				SELECT @IdAppUser = IdAppUser
				FROM Payments_Logs
				WHERE IdPayment = @IdPayment

				IF EXISTS (
						SELECT TOP 1 1
						FROM Payments_Logs
						WHERE IdAppUser = @IdAppUser
							AND IdPaymentType = 4
							AND SubscriptionEndDate > GETDATE()
						)
					SET @IsFullVelocityActive = 1

				IF EXISTS (
						SELECT TOP 1 1
						FROM Payments_Logs
						WHERE IdAppUser = @IdAppUser
							AND IdPaymentType = 2
							AND SubscriptionEndDate > GETDATE()
						)
					SET @IsAgentWebsiteActive = 1

				IF @IsFullVelocityActive = 1
				BEGIN
					SELECT @IdRole = IdRole
						,@RoleName = 'FullVelocitySubscriptionAgent'
					FROM Roles
					WHERE IdWebsite = 618
						AND RoleName = 'FullVelocitySubscriptionAgent'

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

				IF @IsFullVelocityActive = 0
					AND @IsAgentWebsiteActive = 1
				BEGIN
					SELECT @IdRole = IdRole
						,@RoleName = 'AgentWebsiteSubscriptionAgent'
					FROM Roles
					WHERE IdWebsite = 618
						AND RoleName = 'AgentWebsiteSubscriptionAgent'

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

				IF @IsFullVelocityActive = 0
					AND @IsAgentWebsiteActive = 0
				BEGIN
					SELECT @IdRole = IdRole
						,@RoleName = 'FreeSubscriptionAgent'
					FROM Roles
					WHERE IdWebsite = 618
						AND RoleName = 'FreeSubscriptionAgent'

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

				UPDATE Payments_Logs
				SET PaymentStatus = 'uncollectible'
				WHERE IdPayment = @IdPayment
			END
		END
	END
END

GO

GRANT EXEC
	ON [dbo].[usp_CRM_UpdatePaymentLog_AutoRenewal]
	TO [crm]