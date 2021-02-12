SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_CRM_DeleteResetPasswordRequest]
AS 
BEGIN

	UPDATE ResetPasswordRequest
	SET Active = 0
	WHERE DATEDIFF(hour, RequestDate, GETDATE()) > 2
	AND Active = 1

END
GO
GRANT EXEC
	ON [dbo].usp_CRM_DeleteResetPasswordRequest
	TO [crm]
	
