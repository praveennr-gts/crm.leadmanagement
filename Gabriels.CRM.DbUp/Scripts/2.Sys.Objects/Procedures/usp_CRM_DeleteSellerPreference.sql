SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_DeleteSellerPreference (@IdPreference INT)
AS
BEGIN
	DELETE
	FROM SellerPreference
	WHERE IdPreference = @IdPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteSellerPreference
	TO [crm]