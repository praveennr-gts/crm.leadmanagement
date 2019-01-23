SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddEmailNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddEmailNotification
GO

CREATE PROCEDURE [dbo].[usp_CRM_AddEmailNotification] @IdNotificationType INT
	,@Comments VARCHAR(4000)
	,@IdAppUser INT
	,@NotificationData VARCHAR(MAX)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@UserSignupNotification INT

	IF (@IdNotificationType = 1)
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM AppUser
		WHERE IdAppUser = @IdAppUser

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		SELECT @UserSignupNotification = UserSignupNotification
		FROM Configuration_Website_Settings
		WHERE IdWebsite = @IdWebsite

		IF (@UserSignupNotification = 1)
		BEGIN
			INSERT INTO Queue_EmailNotification (
				IdNotificationType
				,ProcessStatus
				,Comments
				,IdAppUser
				,NotificationData
				)
			SELECT @IdNotificationType
				,0
				,@Comments
				,@IdAppUser
				,@NotificationData
		END
	END
	ELSE
		INSERT INTO Queue_EmailNotification (
			IdNotificationType
			,ProcessStatus
			,Comments
			,IdAppUser
			,NotificationData
			)
		SELECT @IdNotificationType
			,0
			,@Comments
			,@IdAppUser
			,@NotificationData
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEmailNotification
	TO [crm]