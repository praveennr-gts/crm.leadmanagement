SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_AddPaymentLog @IdAppUser INT
	,@IdPaymentType INT
	,@StripeSessionId VARCHAR(100)
	,@IdListing VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdPayment INT

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Payments_Logs
			WHERE StripeSessionId = @StripeSessionId
			)
	BEGIN
		INSERT INTO Payments_Logs (
			IdAppUser
			,IdPaymentType
			,StripeSessionId
			,IdListing
			,DateCreated
			)
		SELECT @IdAppUser
			,@IdPaymentType
			,@StripeSessionId
			,@IdListing
			,GETDATE()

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