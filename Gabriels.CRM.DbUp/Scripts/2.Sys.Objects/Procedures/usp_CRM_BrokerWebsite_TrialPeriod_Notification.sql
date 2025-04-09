SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_TrialPeriod_Notification]
AS
BEGIN
	DECLARE @TrialPeriodDay INT
		,@MinId INT
		,@MaxId INT
		,@IdAppuser INT
		,@IdAppuserContext INT
		,@IdNotificationType INT
		,@NotificationTypeName VARCHAR(300)
	DECLARE @TrialPeriod TABLE (
		Id INT Identity(1, 1)
		,IdAppuser INT
		,DayCount INT
		)

	INSERT INTO @TrialPeriod (
		IdAppuser
		,DayCount
		)
	SELECT DISTINCT IdAppuser
		,DATEDIFF(dd, CONVERT(VARCHAR(10), TrialStartDate, 121), CONVERT(VARCHAR(10), GETDATE(), 121))
	FROM BrokerWebsite_TrialPeriod WITH (NOLOCK)
	WHERE DATEDIFF(dd, CONVERT(VARCHAR(10), TrialStartDate, 121), CONVERT(VARCHAR(10), GETDATE(), 121)) IN (
			1
			,11
			,13
			,14
			)

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM @TrialPeriod
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @IdAppuser = (
				SELECT IdAppuser
				FROM @TrialPeriod
				WHERE Id = @MinId
				)
		SET @IdAppuserContext = (
				SELECT IdAppuserContext
				FROM vw_AppUser_AppUserContexts
				WHERE IdAppuser = @IdAppuser
					AND DefaultContext = 1
				)
		SET @TrialPeriodDay = (
				SELECT DayCount
				FROM @TrialPeriod
				WHERE Id = @MinId
				)

		IF (@TrialPeriodDay = 1)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
				,@NotificationTypeName = [Description]
			FROM NotificationType
			WHERE [Description] = 'Day One - Upon Accessing Tools'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @NotificationTypeName
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END
		ELSE IF (@TrialPeriodDay = 11)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
				,@NotificationTypeName = [Description]
			FROM NotificationType
			WHERE [Description] = 'Day 11 - 72 Hours Before Trial Ends'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @NotificationTypeName
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END
		ELSE IF (@TrialPeriodDay = 13)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
				,@NotificationTypeName = [Description]
			FROM NotificationType
			WHERE [Description] = 'Day 13 - 24 Hours Before Trial Ends'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @NotificationTypeName
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END
		ELSE IF (@TrialPeriodDay = 14)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
				,@NotificationTypeName = [Description]
			FROM NotificationType
			WHERE [Description] = 'Day 14 - Final Day of Trial Period'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @NotificationTypeName
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END

		SET @MinId = @MinId + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_TrialPeriod_Notification
	TO [crm]