SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_DeleteSellerPreference (@IdSellerPreference INT)
AS
BEGIN
	DELETE
	FROM SellerPreference
	WHERE IdSellerPreference = @IdSellerPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteSellerPreference
	TO [crm]