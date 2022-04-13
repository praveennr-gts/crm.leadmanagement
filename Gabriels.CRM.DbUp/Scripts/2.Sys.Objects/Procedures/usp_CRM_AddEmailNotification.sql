SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddEmailNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddEmailNotification
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AddEmailNotification] @IdNotificationType INT
	,@Comments VARCHAR(4000)
	,@IdAppUserContext INT
	,@NotificationData VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@UserSignupNotification INT
		,@AddNotificationToQueue BIT = 1
		,@IdAppUser INT
		,@IdNotificationEmail INT

	SET @IdAppUser = (
			SELECT IdAppuser
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @IdAppUserContext
			)

	IF (
			@IdNotificationType IN (
				1
				,8
				)
			)
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM vw_AppUser_AppUserContexts
		WHERE IdAppUserContext = @IdAppUserContext

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END

	IF EXISTS (
			SELECT 1
			FROM Configuration_Website_Notification
			WHERE IdWebsite = @IdWebsite
				AND IdNotificationType = @IdNotificationType
				AND Active = 0
			)
		SET @AddNotificationToQueue = 0

	IF @AddNotificationToQueue = 1
	BEGIN
		IF (@IdNotificationType = 1)
		BEGIN
			SELECT @UserSignupNotification = UserSignupNotification
			FROM Configuration_Website_Settings
			WHERE IdWebsite = @IdWebsite

			IF (@UserSignupNotification = 1)
			BEGIN
				IF NOT EXISTS (
						SELECT TOP 1 1
						FROM [Configuration_UnsubscribedNotifications]
						WHERE IdAppuser = @IdAppUser
							AND IdNotificationType = @IdNotificationType
						)
				BEGIN
					INSERT INTO Queue_EmailNotification (
						IdNotificationType
						,ProcessStatus
						,Comments
						,IdAppUser
						,NotificationData
						)
					SELECT @IdNotificationType
						,(
							SELECT IdEmailProcessStatus
							FROM Configuration_EmailProcessStatus
							WHERE [NAME] = 'ReadyToProcess'
							)
						,@Comments
						,@IdAppUser
						,@NotificationData
				END
			END
		END
		ELSE
		BEGIN
			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM [Configuration_UnsubscribedNotifications]
					WHERE IdAppuser = @IdAppUser
						AND IdNotificationType = @IdNotificationType
					)
			BEGIN
				INSERT INTO Queue_EmailNotification (
					IdNotificationType
					,ProcessStatus
					,Comments
					,IdAppUser
					,NotificationData
					)
				SELECT @IdNotificationType
					,(
						SELECT IdEmailProcessStatus
						FROM Configuration_EmailProcessStatus
						WHERE [NAME] = 'ReadyToProcess'
						)
					,@Comments
					,@IdAppUser
					,@NotificationData
			END
		END

		SET @IdNotificationEmail = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
	END

	IF (@IdNotificationEmail IS NULL)
	BEGIN
		RAISERROR (
				'Notification was not added!'
				,16
				,1
				);
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AddEmailNotification]
	TO [crm]
GO

