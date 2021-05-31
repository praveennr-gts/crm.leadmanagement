SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AddTokenRequest] @Email NVARCHAR(500)
	,@ResetPasswordToken NVARCHAR(500)
	,@RequestType VARCHAR(50)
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
		INSERT INTO TokenRequest (
			[Email]
			,Token
			,Active
			,RequestDate
			,RequestType
			)
		SELECT @Email
			,@ResetPasswordToken
			,1
			,GETDATE()
			,@RequestType
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddTokenRequest
	TO [crm]