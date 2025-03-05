SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateAppUserPassword] @IdAppUser VARCHAR(500)
	,@Password VARCHAR(500)
AS
BEGIN
	UPDATE a
	SET a.Password = @Password
		,a.DateUpdated = GETDATE()
		,a.IsPasswordUpdated = 1
	FROM AppUser a
	WHERE a.IdAppUser = @IdAppUser

	DECLARE @IdAppUserContext INT

	SELECT @IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser

	EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 68
		,@Comments = 'Password Updated'
		,@IdAppUserContext = @IdAppUserContext
		,@NotificationData = NULL

	UPDATE AppUser_TemporaryLoginTokenDetails
	SET IsPasswordUpdated = 1
	WHERE IdAppUser = @IdAppUser --- AND ISNULL(IsPasswordUpdated,0)=0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUserPassword
	TO [crm]