SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CancelSubscription] @SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	DECLARE @StripeSessionId VARCHAR(100)
		,@IdListing VARCHAR(50)
		,@IdPaymentType INT
		,@IdAppuser INT
		,@MonthlyExists BIT = 0
		,@AnnualExists BIT = 0
		,@SubscriptionEndDateForUpgrade DATETIME
	
		SELECT @StripeSessionId = SubscriptionId
		,@IdListing = IdListing
		,@IdPaymentType = IdPaymentType
		,@IdAppuser = IdAppuser
		FROM Payments_Logs
		WHERE SubscriptionId = @SubscriptionId						

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdListing = @IdListing
				AND B.PaymentType = 'MonthlyPropertyWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @MonthlyExists = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND A.IdListing = @IdListing
				AND B.PaymentType = 'AnnualPropertyWebsite'
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @AnnualExists = 1
	END

	IF @MonthlyExists = 1
		AND @AnnualExists = 1
	BEGIN
		SELECT @SubscriptionEndDateForUpgrade = A.SubscriptionEndDate
		FROM Payments_Logs A
		INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
		WHERE A.IdAppUser = @IdAppuser
			AND A.IdListing = @IdListing
			AND B.PaymentType = 'AnnualPropertyWebsite'
			AND A.PaymentStatus = 'paid'
			AND A.SubscriptionEndDate > Getdate()
	END

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId

	IF @IdPaymentType IN (
			5
			,6
			) 
	BEGIN
		UPDATE Listing_PropertyWebsite
		SET DateExpired = @SubscriptionEndDate
		WHERE IdListing = @IdListing
	END

	IF @MonthlyExists = 1
		AND @AnnualExists = 1
	BEGIN
		UPDATE Listing_PropertyWebsite
		SET DateExpired = @SubscriptionEndDateForUpgrade
		WHERE IdListing = @IdListing
	END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelSubscription
	TO [crm]