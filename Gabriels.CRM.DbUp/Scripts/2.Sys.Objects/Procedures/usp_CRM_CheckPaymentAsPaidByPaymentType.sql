SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CheckPaymentAsPaidByPaymentType] @IdPaymentType INT
	,@IdAppUser INT
	,@IdListing VARCHAR(200) = NULL
	,@IdAgent VARCHAR(200) = NULL
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs WITH (NOLOCK)
			WHERE IdPaymentType = @IdPaymentType
				AND PaymentStatus = 'paid'
				AND SubscriptionEndDate > Getdate()
				AND (
					IdListing = @IdListing
					OR (
						ISNULL(IdListing, '') = ''
						AND @IdListing IS NULL
						)
					)
				AND (
					IdAgent = @IdAgent
					OR (
						ISNULL(IdAgent, '') = ''
						AND @IdAgent IS NULL
						)
					)
				AND IdAppUser = @IdAppUser
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckPaymentAsPaidByPaymentType
	TO [crm]