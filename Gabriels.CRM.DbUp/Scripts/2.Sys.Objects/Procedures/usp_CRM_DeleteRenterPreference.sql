SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_DeleteRenterPreference (@IdPreference INT)
AS
BEGIN
	DELETE
	FROM RenterPreference
	WHERE IdPreference = @IdPreference
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteRenterPreference
	TO [crm]