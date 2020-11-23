SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_DeleteRenterPreference (@IdRenterPreference INT)
AS
BEGIN
	DELETE
	FROM RenterPreference
	WHERE IdRenterPreference = @IdRenterPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteRenterPreference
	TO [crm]