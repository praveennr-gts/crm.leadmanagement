SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC usp_CRM_AddPaymentLog @IdAppUser = 8976,@IdPaymentType=4,@StripeSessionId='Stripetest',@IdListing=NULL,
--@SubscriptionEndDate = '2021-07-27 08:08:57.113'

CREATE OR ALTER PROCEDURE usp_CRM_AddPaymentLog @IdAppUser INT
	,@IdPaymentType INT
	,@StripeSessionId VARCHAR(100)
	,@IdListing VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	DECLARE @IdPayment INT

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs
			WHERE StripeSessionId = @StripeSessionId
			)
		AND NOT EXISTS(
				SELECT TOP 1 1
				FROM Payments_Logs
				WHERE IdAppuser = @IdAppUser AND  @IdPaymentType <> 3 AND ISNULL(PaymentStatus,'') = 'paid')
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
		SELECT NULL AS IdPayment
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddPaymentLog
	TO [crm]