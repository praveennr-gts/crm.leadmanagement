SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentTypeByProductId @StripeProductId VARCHAR(100)
AS
BEGIN
	SELECT a.*
	FROM Payments_Logs a
	INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
	WHERE b.StripeProductId = @StripeProductId
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentTypeByProductId
	TO [crm]