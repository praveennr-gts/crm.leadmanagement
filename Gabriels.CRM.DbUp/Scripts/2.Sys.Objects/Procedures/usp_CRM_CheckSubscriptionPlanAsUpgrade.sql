SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CheckSubscriptionPlanAsUpgrade] @SubscriptionPlanType INT
	,@IdAppUser INT
	,@IdListing VARCHAR(300) = NULL
AS
BEGIN
	IF (
			ISNULL(@IdListing, '') <> ''
			OR @IdListing IS NOT NULL
			)
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs A
				INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
				WHERE A.IdAppUser = @IdAppuser
					AND A.IdListing = @IdListing
					AND @SubscriptionPlanType = 2
					AND B.PaymentType = 'MonthlyPropertyWebsite'
					AND A.PaymentStatus = 'paid'
					AND A.SubscriptionEndDate > Getdate()
				)
			SELECT 1 AS Result
		ELSE
			SELECT 0 AS Result
	END
	ELSE
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs A
				INNER JOIN Configuration_PaymentTypes B ON A.IdPaymentType = B.IdPaymentType
				WHERE A.IdAppUser = @IdAppuser
					AND @SubscriptionPlanType = 2
					AND B.PaymentType = 'MonthlyAgentWebsite'
					AND A.PaymentStatus = 'paid'
					AND A.SubscriptionEndDate > Getdate()
				)
			SELECT 1 AS Result
		ELSE
			SELECT 0 AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckSubscriptionPlanAsUpgrade
	TO [crm]