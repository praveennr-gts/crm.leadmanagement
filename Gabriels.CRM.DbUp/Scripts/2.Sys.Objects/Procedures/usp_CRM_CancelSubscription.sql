SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CancelSubscription] @SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
	,@IdListing NVARCHAR(50) = NULL
AS
BEGIN
	DECLARE @StripeSessionId VARCHAR(100)
		,@IdPaymentType INT
		,@IdAppuser INT
		,@MonthlyExists BIT = 0
		,@AnnualExists BIT = 0
		,@SubscriptionEndDateForUpgrade DATETIME
		,@IdPaymentType_Check_IdListing INT = 0
	
		IF (ISNULL(@SubscriptionId,'') <> '')
		BEGIN
			SELECT @StripeSessionId = SubscriptionId
				,@IdListing = IdListing
				,@IdPaymentType = IdPaymentType
				,@IdAppuser = IdAppuser
			FROM Payments_Logs
			WHERE SubscriptionId = @SubscriptionId
		END

		IF (
			ISNULL(@SubscriptionId, '') = ''
			AND ISNULL(@IdListing, '') <> ''
			)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM Payments_Logs WITH (NOLOCK)
						WHERE IdListing = @IdListing
							AND IdPaymentType IN (
								5
								,6
								)
						)
				BEGIN
					SET @IdPaymentType_Check_IdListing = 1
				END
			END								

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
			) OR @IdPaymentType_Check_IdListing = 1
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

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE IdListing = @IdListing

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelSubscription
	TO [crm]