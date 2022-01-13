SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

---EXEC [usp_usp_CRM_UpdateAppUser_CloseDataLinkModal] @IdAppUser = 9280
CREATE
	OR

ALTER PROCEDURE usp_usp_CRM_UpdateAppUser_CloseDataLinkModal @IdAppUser INT
	
AS
BEGIN
	DECLARE @ExistingDoNotResendVerificationEmail  BIT
		,@IdAppUserContext INT

	SELECT @ExistingDoNotResendVerificationEmail  = ISNULL(DoNotResendVerificationEmail, 0)
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	UPDATE AppUser
	SET DoNotResendVerificationEmail = 1
	WHERE IdAppUser = @IdAppUser
	
	IF @ExistingDoNotResendVerificationEmail = 0
	SELECT 0 AS DoNotResendVerificationEmail
	ELSE 
	SELECT 1 AS DoNotResendVerificationEmail

END
GO

GRANT EXEC
	ON [dbo].usp_usp_CRM_UpdateAppUser_CloseDataLinkModal
	TO [crm]