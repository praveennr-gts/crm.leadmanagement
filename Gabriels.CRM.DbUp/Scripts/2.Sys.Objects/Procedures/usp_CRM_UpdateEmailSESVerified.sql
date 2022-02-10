SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateEmailSESVerified] @IdAppUserContext INT
	,@Email VARCHAR(200)
	,@IsEmailSESVerfied BIT
AS
BEGIN
	UPDATE a
	SET a.ContactEmail = @Email
		,a.IsEmailSESVerfied = @IsEmailSESVerfied
	FROM AppUser a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	WHERE b.IdAppUserContext = @IdAppUserContext
		AND b.IsDefault = 1

	IF @IsEmailSESVerfied = 1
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
		WHERE b.UINotificationName IN (
				'Activate Amazon SES'
				,'Verify Amazon Primary Email Address'
				)
			AND c.IdAppUserContext = @IdAppUserContext
			AND a.IdUINotificationStatus = 4

		UPDATE AppUser
		SET Email = @Email
			,ExistingSESVerifiedEmail = NULL
		FROM AppUser a
		INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
		WHERE b.IdAppUserContext = @IdAppUserContext
	END
END

GRANT EXEC
	ON [dbo].usp_CRM_UpdateEmailSESVerified
	TO [crm]