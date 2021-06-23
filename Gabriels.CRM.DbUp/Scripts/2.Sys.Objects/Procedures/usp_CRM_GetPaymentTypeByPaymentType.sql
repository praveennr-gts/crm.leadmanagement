SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentTypeByPaymentType @IdPaymentType INT
AS
BEGIN
	SELECT * FROM Configuration_PaymentTypes 
	WHERE IdPaymentType = @IdPaymentType
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentTypeByPaymentType
	TO [crm]