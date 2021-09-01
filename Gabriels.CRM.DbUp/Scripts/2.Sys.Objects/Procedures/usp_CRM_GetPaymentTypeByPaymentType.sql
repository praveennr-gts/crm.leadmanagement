SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetPaymentTypeByPaymentType @PaymentType VARCHAR(100)
AS
BEGIN
	SELECT * FROM Configuration_PaymentTypes 
	WHERE PaymentType = @PaymentType
	
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPaymentTypeByPaymentType
	TO [crm]