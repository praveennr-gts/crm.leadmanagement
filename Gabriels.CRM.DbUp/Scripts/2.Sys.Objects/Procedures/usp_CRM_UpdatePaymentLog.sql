SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_UpdatePaymentLog @StripeSessionId VARCHAR(100)
	,@InvoiceId VARCHAR(100) = NULL
	,@InvoiceStatus VARCHAR(100) = NULL
	,@PaymentIntentId VARCHAR(100) = NULL
	,@PaymentStatus VARCHAR(100) = NULL
	,@AdditionalInfo VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdRole INT
		,@IdAppUser INT

	UPDATE Payments_Logs
	SET InvoiceId = ISNULL(@InvoiceId, InvoiceId)
		,InvoiceStatus = ISNULL(@InvoiceStatus, InvoiceStatus)
		,PaymentIntentId = ISNULL(@PaymentIntentId, PaymentIntentId)
		,PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,AdditionalInfo = ISNULL(@AdditionalInfo, AdditionalInfo)
		,DateUpdated = GETDATE()
	WHERE StripeSessionId = @StripeSessionId

	IF @PaymentStatus = 'Success'
	BEGIN
		SELECT @IdAppUser = IdAppUser
			,@IdRole = b.IdRole
		FROM Payments_Logs a
		INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
		WHERE StripeSessionId = @StripeSessionId

		UPDATE a
		SET a.IdRole = @IdRole
		FROM AppUser_Context_Roles a
		INNER JOIN AppUser_Contexts b ON a.IdAppUserContext = b.IdAppUserContext
		WHERE b.IdAppUser = @IdAppUser
			AND b.IsDefault = 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdatePaymentLog
	TO [crm]