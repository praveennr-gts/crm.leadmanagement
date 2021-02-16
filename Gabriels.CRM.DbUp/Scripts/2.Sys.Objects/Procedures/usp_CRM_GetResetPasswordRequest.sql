SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_CRM_GetResetPasswordRequest]
	@ResetPasswordToken NVARCHAR(500)
AS
BEGIN

	SELECT ISNULL(Email,'') as Email
	FROM ResetPasswordRequest
	WHERE ResetPasswordToken = @ResetPasswordToken
	AND Active = 1

END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetResetPasswordRequest
	TO [crm]