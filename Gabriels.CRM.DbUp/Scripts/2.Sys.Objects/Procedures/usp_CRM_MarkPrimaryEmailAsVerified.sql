SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_MarkPrimaryEmailAsVerified @IdAppUserContext INT
AS
BEGIN
	INSERT INTO AppUser_PrimaryEmail_Update_Log (
		IdAppUser
		,ExistingPrimaryEmail
		,NewPrimaryEmail
		)
	SELECT a.IdAppUser
		,Email
		,@Email
	FROM AppUser a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext
		AND b.IsDefault = 1

	UPDATE a
	SET a.IdUINotificationStatus = 5
	FROM AppUser_UINotification a
	INNER JOIN Configuration_UINotification b ON a.IdUINotificationType = b.IdUINotificationType
	INNER JOIN AppUser_Contexts c ON a.IdAppUser = c.IdAppUser
	WHERE b.UINotificationName IN ('Verify Primary Email Address')
		AND c.IdAppUserContext = @IdAppUserContext
		AND a.IdUINotificationStatus = 4

	UPDATE AppUser
	SET Email = @Email
		,ExistingSESVerifiedEmail = NULL
	FROM AppUser a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser


	WHERE b.IdAppUserContext = @IdAppUserContext
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_MarkPrimaryEmailAsVerified
	TO [crm]