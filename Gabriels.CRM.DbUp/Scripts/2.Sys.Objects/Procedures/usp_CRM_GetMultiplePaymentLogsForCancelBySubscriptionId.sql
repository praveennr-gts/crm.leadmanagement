SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId] @SubscriptionId VARCHAR(200)
	,@IdListing VARCHAR(300) = NULL
	,@IsSingleInvoiceSubscription BIT = 0
	,@IdAgent VARCHAR(300) = NULL
AS
BEGIN
	DECLARE @IdPaymentType INT
		,@IdAppuser INT
	DECLARE @SubscriptionList AS TABLE (SubscriptionId VARCHAR(200))

	SELECT @IdPaymentType = IdPaymentType
		,@IdAppuser = IdAppuser
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId
		AND IdPaymentType IN (
			2
			,9
			,5
			,6
			,15
			,16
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
		WHERE IdListing = @IdListing
			AND IdPaymentType IN (
				8
				,10
				)
			AND PaymentStatus = 'Paid'
			AND ISNULL(SubscriptionId, '') <> ''
	END

	IF @IdPaymentType IN (
			15
			,16
			)
	BEGIN
		INSERT INTO @SubscriptionList (SubscriptionId)
		SELECT DISTINCT SubscriptionId
		FROM Payments_Logs
		WHERE IdAgent = @IdAgent
			AND IdPaymentType IN (17)
			AND PaymentStatus = 'Paid'
			AND ISNULL(SubscriptionId, '') <> ''
	END

	IF @IsSingleInvoiceSubscription = 0
	BEGIN
		INSERT INTO @SubscriptionList (SubscriptionId)
		SELECT @SubscriptionId
	END

	IF @IsSingleInvoiceSubscription = 1
		AND @IdPaymentType IN (
			6
			,9
			,16
			)
	BEGIN
		INSERT INTO @SubscriptionList (SubscriptionId)
		SELECT @SubscriptionId
	END

	SELECT DISTINCT SubscriptionId
	FROM @SubscriptionList
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMultiplePaymentLogsForCancelBySubscriptionId
	TO [crm]