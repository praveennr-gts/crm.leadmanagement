SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Admin_SetCityHomesUserActive] @IdAppUser INT
	,@PackageType VARCHAR(30) = NULL

AS
BEGIN

	UPDATE AppUser
		SET Active = 'Y'
		WHERE IdAppUser = @IdAppUser

	INSERT INTO UserActivateDeactivateLogs (
		IdAppuser
		,Active
		,LoggedDate
		)
		SELECT @IdAppuser
			,'Y'
			,GETDATE()

	IF @PackageType = 'Free'
	BEGIN

		DECLARE @IdNotificationType INT
			,@IdAppUserContext INT

		SELECT @IdAppUserContext = IdAppUserContext
			FROM vw_AppUser_AppUserContexts
			WHERE IdAppUser = @IdAppUser
				AND DefaultContext = 1

		SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
			,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = 'the Free Account'

	END

END
GO

GRANT EXEC
	ON [dbo].usp_Admin_SetCityHomesUserActive
	TO [crm]