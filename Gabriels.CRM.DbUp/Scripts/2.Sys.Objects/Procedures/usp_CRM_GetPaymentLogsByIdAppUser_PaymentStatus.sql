SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentLogsByIdAppUser_PaymentStatus @IdAppUser INT
	,@PaymentStatus VARCHAR(100) = NULL
AS
BEGIN
	SELECT *
	FROM Payments_Logs
	WHERE IdAppUser = @IdAppUser
		AND PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogsByIdAppUser_PaymentStatus
	TO [crm]