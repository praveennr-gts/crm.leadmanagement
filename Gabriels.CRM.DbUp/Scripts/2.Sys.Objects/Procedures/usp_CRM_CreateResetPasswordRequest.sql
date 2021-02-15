SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_CRM_CreateResetPasswordRequest] @Email NVARCHAR(500)
	,@ResetPasswordToken NVARCHAR(500)
AS
BEGIN
	IF (
			ISNULL(@Email, '') <> ''
			AND EXISTS (
				SELECT 1
				FROM Appuser
				WHERE LTRIM(RTRIM(Email)) = LTRIM(RTRIM(@Email))
				)
			)
	BEGIN
		INSERT INTO ResetPasswordRequest (
			[Email]
			,ResetPasswordToken
			,Active
			,RequestDate
			)
		SELECT @Email
			,@ResetPasswordToken
			,1
			,GETDATE()
	END
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CreateResetPasswordRequest
	TO [crm]