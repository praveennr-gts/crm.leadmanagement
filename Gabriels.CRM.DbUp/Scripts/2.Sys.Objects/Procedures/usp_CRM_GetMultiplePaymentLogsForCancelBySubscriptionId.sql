SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId] @SubscriptionId VARCHAR(200)
AS
BEGIN
	DECLARE @IdPaymentType INT
		,@IdAppuser INT
		,@IdListing VARCHAR(200)
	DECLARE @SubscriptionList AS TABLE (SubscriptionId VARCHAR(200))

	SELECT @IdPaymentType = IdPaymentType
		,@IdAppuser = IdAppuser
		,@IdListing = IdListing
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId
		AND IdPaymentType IN (
			2
			,9
			,5
			,6
			)

	IF @IdPaymentType IN (
			2
			,9
			)
	BEGIN
		INSERT INTO @SubscriptionList (SubscriptionId)
		SELECT DISTINCT SubscriptionId
		FROM Payments_Logs
		WHERE IdAppuser = @IdAppuser
			AND IdPaymentType IN (
				7
				,11
				)
			AND PaymentStatus = 'Paid'
			AND ISNULL(SubscriptionId, '') <> ''
	END

	IF @IdPaymentType IN (
			5
			,6
			)
	BEGIN
		INSERT INTO @SubscriptionList (SubscriptionId)
		SELECT DISTINCT SubscriptionId
		FROM Payments_Logs
		WHERE IdAppuser = @IdAppuser
			AND IdListing = @IdListing
			AND IdPaymentType IN (
				8
				,10
				)
			AND PaymentStatus = 'Paid'
			AND ISNULL(SubscriptionId, '') <> ''
	END

	INSERT INTO @SubscriptionList (SubscriptionId)
	SELECT @SubscriptionId

	SELECT DISTINCT SubscriptionId
	FROM @SubscriptionList
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId]
	TO [crm]
