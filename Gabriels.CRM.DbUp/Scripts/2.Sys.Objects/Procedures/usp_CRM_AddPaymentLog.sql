
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--EXEC usp_CRM_AddPaymentLog @IdAppUser = 8976,@IdPaymentType=4,@StripeSessionId='Stripetest',@IdListing=NULL,
--@SubscriptionEndDate = '2021-07-27 08:08:57.113'
CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AddPaymentLog] @IdAppUser INT
	,@IdPaymentType INT
	,@StripeSessionId VARCHAR(100)
	,@IdListing VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdPayment INT

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs
			WHERE StripeSessionId = @StripeSessionId
			AND IdPaymentType = @IdPaymentType
			)
		AND NOT EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs a
					INNER JOIN Configuration_PaymentTypes b 
						ON a.IdPaymentType = b.IdPaymentType
				WHERE IdAppUser = @IdAppUser
					AND a.IdPaymentType = @IdPaymentType
					AND b.PaymentType IN (
						'PropertyWebsite'
						,'FullVelocity'
						)
					AND (PaymentStatus = 'paid'
						OR (PaymentStatus = 'canceled'
							AND SubscriptionEndDate > GETDATE()))
				)
	BEGIN
		INSERT INTO Payments_Logs (
			IdAppUser
			,IdPaymentType
			,StripeSessionId
			,IdListing
			,DateCreated
			,SubscriptionEndDate
			)
		SELECT @IdAppUser
			,@IdPaymentType
			,@StripeSessionId
			,@IdListing
			,GETDATE()
			,@SubscriptionEndDate

		SET @IdPayment = SCOPE_IDENTITY()

		SELECT @IdPayment AS IdPayment
	END
	ELSE
	BEGIN
		DECLARE @ErrorMessage NVARCHAR(MAX); 
		DECLARE @PaymentTypeName VARCHAR(300)

			SELECT @PaymentTypeName = PaymentType
			FROM Configuration_PaymentTypes
			WHERE IdPaymentType = @IdPaymentType

		SET @ErrorMessage = 'Payment already exists for ' + @PaymentTypeName + ' Subscription'

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddPaymentLog
	TO [crm]
