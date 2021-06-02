SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentLogByIdPayment @IdPayment INT
AS
BEGIN
	SELECT *
	FROM Payments_Logs
	WHERE IdPayment = @IdPayment
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentLogByIdPayment
	TO [crm]