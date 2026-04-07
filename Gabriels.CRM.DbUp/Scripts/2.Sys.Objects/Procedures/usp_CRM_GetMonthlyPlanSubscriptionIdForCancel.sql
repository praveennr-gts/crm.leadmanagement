SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetMonthlyPlanSubscriptionIdForCancel] @IdAppUser INT
	,@IdListing VARCHAR(300) = NULL
	,@IdAgent VARCHAR(300) = NULL
AS
BEGIN
	DECLARE @MonthlyExists BIT = 0
		,@AnnualExists BIT = 0
		,@SubscriptionId VARCHAR(100) = NULL

	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs A
			INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
			WHERE A.IdAppUser = @IdAppuser
				AND (
					A.IdListing = @IdListing
					OR (
						ISNULL(@IdListing, '') = ''
						AND ISNULL(@IdAgent, '') = ''
						)
					OR A.IdAgent = @IdAgent
					)
				AND B.PaymentType IN (
					'MonthlyPropertyWebsite'
					,'MonthlyAgentWebsite'
					,'MonthlyBrokerAgentWebsite'
					)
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
				AND (
					A.IdListing = @IdListing
					OR (
						ISNULL(@IdListing, '') = ''
						AND ISNULL(@IdAgent, '') = ''
						)
					OR A.IdAgent = @IdAgent
					)
				AND B.PaymentType IN (
					'AnnualPropertyWebsite'
					,'AnnualAgentWebsite'
					,'AnnualBrokerAgentWebsite'
					)
				AND A.PaymentStatus = 'paid'
				AND A.SubscriptionEndDate > Getdate()
			)
	BEGIN
		SET @AnnualExists = 1
	END

	IF @MonthlyExists = 1
		AND @AnnualExists = 1
	BEGIN
		SELECT @SubscriptionId = A.SubscriptionId
		FROM Payments_Logs A
		INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
		WHERE A.IdAppUser = @IdAppuser
			AND (
				A.IdListing = @IdListing
				OR (
					ISNULL(@IdListing, '') = ''
					AND ISNULL(@IdAgent, '') = ''
					)
				OR A.IdAgent = @IdAgent
				)
			AND B.PaymentType IN (
				'MonthlyPropertyWebsite'
				,'MonthlyAgentWebsite'
				,'MonthlyBrokerAgentWebsite'
				)
			AND A.PaymentStatus = 'paid'
			AND A.SubscriptionEndDate > Getdate()
	END

	SELECT @SubscriptionId AS SubscriptionId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMonthlyPlanSubscriptionIdForCancel
	TO [crm]