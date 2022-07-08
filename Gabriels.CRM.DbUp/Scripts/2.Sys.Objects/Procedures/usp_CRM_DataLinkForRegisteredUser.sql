SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
---EXEC [usp_CRM_DataLinkForRegisteredUser] @IdAgent='agent-26',@IdAccountGroup=680,@IdAccount=2,@IdAppUser=9276
CREATE 	OR ALTER PROCEDURE [dbo].[usp_CRM_DataLinkForRegisteredUser] @IdAgent VARCHAR(300)
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUser INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@OldIdAgent VARCHAR(300)
		,@IsDataLinkCompleted BIT
		,@IdNotificationType INT
        ,@IdAppUserContext INT

	SET @IdAgent = LOWER(@IdAgent)

	SELECT @OldIdAgent = IdAgent
	,@IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_Agent
			WHERE IdAgent = @IdAgent
				AND IdAccountGroup = 680
			)
	BEGIN
		SELECT @IdAccount = IdAccount
			,@IdAccountGroup = IdAccountGroup
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_Agent
		WHERE IdAccountGroup = 680
			AND IdAgent = @IdAgent

		UPDATE AppUser_Contexts
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE IdAppUser = @IdAppUser

		UPDATE Auxiliary_Agent
		SET Active = 'N'
		WHERE IdAgent = @OldIdAgent
			AND IdAccountGroup = 680

		UPDATE a
		SET a.IdUINotificationStatus = 5
		FROM AppUser_UINotification a
		INNER JOIN Configuration_UINotification b ON a.IdUINotificationType = b.IdUINotificationType
		WHERE b.UINotificationName = 'Data Link Notification'
			AND a.IdAppUser = @IdAppUser
			AND a.IdUINotificationStatus = 4

		UPDATE AppUser
		SET IsDataLinkCompleted = 1
			,DoNotShowDataLinkModel = 1
		WHERE IdAppUser = @IdAppUser

		SELECT @IsDataLinkCompleted = IsDataLinkCompleted
		FROM AppUser 
		WHERE IdAppUser = @IdAppUser

		IF @IsDataLinkCompleted = 1
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END

	END
	ELSE
	BEGIN
		SET @AccountHierarchy = (
				SELECT TOP 1 AccountHierarchy
				FROM Cache_ParentAccounts
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
				)

		UPDATE Cache_Agent
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE IdAgent = @OldIdAgent
			AND IdAccountGroup = @IdAccountGroup

		UPDATE Cache_Agent_ContactInfo
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE IdAgent = @OldIdAgent
			AND IdAccountGroup = @IdAccountGroup

		UPDATE AppUser_Contexts
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE IdAppUser = @IdAppUser

		UPDATE Auxiliary_Agent
		SET Active = 'N'
		WHERE IdAgent = @OldIdAgent
			AND IdAccountGroup = 680

		INSERT INTO Cache_Agent_RegisteredUsers (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhonePrimary
			,AccountHierarchy
			)
		SELECT AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhonePrimary
			,AccountHierarchy
		FROM Cache_Agent
		WHERE IdAgent = @IdAgent
			AND IdAccountGroup = 680

		INSERT INTO Cache_Agent_ContactInfo_RegisteredUsers (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhonePrimary
			,AccountHierarchy
			)
		SELECT AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AgentPhonePrimary
			,AccountHierarchy
		FROM Cache_Agent_ContactInfo
		WHERE IdAgent = @IdAgent
			AND IdAccountGroup = 680

		UPDATE a
		SET a.IdUINotificationStatus = 5
		FROM AppUser_UINotification a
		INNER JOIN Configuration_UINotification b ON a.IdUINotificationType = b.IdUINotificationType
		WHERE b.UINotificationName = 'Data Link Notification'
			AND a.IdAppUser = @IdAppUser
			AND a.IdUINotificationStatus = 4

		UPDATE AppUser
		SET IsDataLinkCompleted = 1
			,DoNotShowDataLinkModel = 1
		WHERE IdAppUser = @IdAppUser

		SELECT @IsDataLinkCompleted = IsDataLinkCompleted
		FROM AppUser 
		WHERE IdAppUser = @IdAppUser

		IF @IsDataLinkCompleted = 1
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END
	END
END

GO

GRANT EXEC
	ON [dbo].[usp_CRM_DataLinkForRegisteredUser]
	TO [crm]