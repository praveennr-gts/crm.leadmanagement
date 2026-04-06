SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetPaymentTypes]
AS
BEGIN
	SELECT *
	FROM Configuration_PaymentTypes
	ORDER BY IdPaymentType
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetPaymentTypes
	TO [crm]