SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ProcessAutomationNotifications') IS NOT NULL
	DROP PROCEDURE usp_Utility_ProcessAutomationNotifications
GO

CREATE PROCEDURE [dbo].[usp_Utility_ProcessAutomationNotifications] @NotificationType INT
	,@IdMkListingAutomation INT = NULL
AS
BEGIN
	DECLARE @ProcessedNotification TABLE (IdMkListingAutomation INT)
	DECLARE @Min INT
		,@Max INT
	DECLARE @ListingAddress VARCHAR(500)
		,@Subject VARCHAR(500) = 'Listing Announcement'
		,@IdSMTPConfig INT = 3
		,@Body VARCHAR(MAX)
		,@IdWebsite INT
		,@IdListing VARCHAR(50)

	IF @NotificationType = 150
	BEGIN
		UPDATE MkListingAutomation_Notification
		SET IdStatus = 2
		WHERE IdNotificationType = @NotificationType
			AND IdMkListingAutomation = @IdMkListingAutomation

		INSERT INTO dbo.Queue_Email (
			FromAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,DateCreated
			,IdSMTPConfig
			)
		SELECT a.Fromaddress
			,c.Email
			,a.CCEmailAddress
			,a.BCCEmailAddress
			,a.Subject
			,b.NotificationBody
			,Getdate()
			,a.IdSMTPConfig
		FROM Configuration_MkListingAutomation_NotificationTemplate a
		INNER JOIN MkListingAutomation mk ON a.IdWebsite = mk.IdWebsite
		INNER JOIN MkListingAutomation_Notification b ON mk.IdMkListingAutomation = b.IdMkListingAutomation
			AND b.IdNotificationType = a.IdNotificationType
		INNER JOIN AppUser c ON b.IdAppUser = c.IdAppUser
		WHERE b.IdMkListingAutomation = @IdMkListingAutomation
			AND b.IdNotificationType = @NotificationType
			AND b.IdStatus = 2
			AND mk.IdMkListingAutomation = @IdMkListingAutomation

		UPDATE MkListingAutomation_Notification
		SET IdStatus = 1
			,DateSent = GetDate()
		WHERE IdMkListingAutomation = @IdMkListingAutomation
			AND IdNotificationType = 150

		UPDATE MkListingAutomation
		SET DateCompleted = GetDate()
		WHERE IdMkListingAutomation = @IdMkListingAutomation
	END

	IF @NotificationType = 151
	BEGIN
		INSERT INTO @ProcessedNotification
		SELECT a.IdMkListingAutomation
		FROM MkListingAutomation_Notification a
		INNER JOIN MkListingAutomation b ON a.IdMkListingAutomation = b.IdMkListingAutomation
		WHERE IdNotificationType = @NotificationType
			AND IdStatus = 0
			AND b.DateCompleted IS NOT NULL
			AND EXISTS (
				SELECT TOP 1 1
				FROM MkListingAutomation_Notification
				WHERE IdMkListingAutomation = b.IdMkListingAutomation
					AND IdNotificationType = 150
					AND IdStatus = 1
				)

		UPDATE MkListingAutomation_Notification
		SET IdStatus = 2
		WHERE IdNotificationType = @NotificationType
			AND IdMkListingAutomation IN (
				SELECT IdMkListingAutomation
				FROM @ProcessedNotification
				)

		SELECT @Min = Min(IdMkListingAutomation)
			,@Max = Max(IdMkListingAutomation)
		FROM @ProcessedNotification

		WHILE @Min <= @Max
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM MkListingAutomation_Notification
					WHERE IdMkListingAutomation = @Min
						AND IdNotificationType = 150
						AND IdStatus = 1
					)
			BEGIN
				INSERT INTO dbo.Queue_Email (
					FromAddress
					,ToAddress
					,CCAddress
					,BCCAddress
					,[Subject]
					,Body
					,DateCreated
					,IdSMTPConfig
					)
				SELECT a.Fromaddress
					,c.Email
					,a.CCEmailAddress
					,a.BCCEmailAddress
					,a.Subject
					,b.NotificationBody
					,Getdate()
					,a.IdSMTPConfig
				FROM Configuration_MkListingAutomation_NotificationTemplate a
				INNER JOIN MkListingAutomation mk ON a.IdWebsite = mk.IdWebsite
				INNER JOIN MkListingAutomation_Notification b ON mk.IdMkListingAutomation = b.IdMkListingAutomation
					AND b.IdNotificationType = a.IdNotificationType
				INNER JOIN AppUser c ON b.IdAppUser = c.IdAppUser
				WHERE b.IdMkListingAutomation = @Min
					AND b.IdNotificationType = @NotificationType
					AND b.IdStatus = 2

				UPDATE MkListingAutomation_Notification
				SET IdStatus = 1
					,DateSent = GetDate()
				WHERE IdMkListingAutomation = @Min
					AND IdNotificationType = @NotificationType

				UPDATE Queue_DripEmail
				SET ProcessStatus = 0
				WHERE IdCampaign IN (
						SELECT IdCampaign
						FROM MkListingAutomation_Campaign
						WHERE IdMkListingAutomation = @Min
						)
					AND ProcessStatus = 1000

				SELECT @IdWebsite = IdWebsite
					,@IdListing = IdListing
					,@Body = Body
				FROM MKListingAutomation_AnnouncementNotification_Content
				WHERE IdMkListingAutomation = @Min

				SELECT @IdSMTPConfig = IdSMTPConfig
				FROM Configuration_CustomSMTP a
				INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
				WHERE b.IdWEbsite = @IdWebsite

				SELECT @ListingAddress = ListingAddressDisplay
				FROM MkListingAutomation
				WHERE IdMkListingAutomation = @Min

				SET @Subject = @Subject + @ListingAddress

				INSERT INTO dbo.Queue_Email (
					FromAddress
					,ReplyToAddress
					,ToAddress
					,CCAddress
					,BCCAddress
					,[Subject]
					,Body
					,Headers
					,Attachments
					,DateCreated
					,IdSMTPConfig
					,IsPriority
					)
				SELECT 'Velocity CRM <crm@gabriels.net>'
					,''
					,AgentEmail
					,''
					,BCCAddress = 'praveen@gabriels.net,vinoth@gabriels.net,praveennrjobs@gmail.com,acehan@GABRIELS.NET,rpetrescu@GABRIELS.NET'
					,@Subject
					,@Body
					,Headers = ''
					,Attachments = ''
					,DateCreated = GETDATE()
					,IdSMTPConfig = ISNULL(@IdSmtpConfig, 3)
					,IsPriority = 1
				FROM Cache_Agent a
				INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
					AND a.IdAgent = b.IdAgent
				WHERE a.IdWebsite = @IdWebsite
			END

			SELECT @Min = Min(IdMkListingAutomation)
			FROM @ProcessedNotification
			WHERE IdMkListingAutomation > @Min
		END
	END

	IF @NotificationType = 152
	BEGIN
		INSERT INTO @ProcessedNotification
		SELECT a.IdMkListingAutomation
		FROM MkListingAutomation_Notification a
		INNER JOIN MkListingAutomation b ON a.IdMkListingAutomation = b.IdMkListingAutomation
		WHERE IdNotificationType = @NotificationType
			AND IdStatus = 0

		DELETE
		FROM @ProcessedNotification
		WHERE IdMkListingAutomation NOT IN (
				SELECT IdMkListingAutomation
				FROM MkListingAutomation_Notification
				WHERE IdNotificationType = 151
					AND IdStatus = 1
					AND DateDiff(hour, DateSent, Getdate()) > 24
				)

		SELECT @Min = Min(IdMkListingAutomation)
			,@Max = Max(IdMkListingAutomation)
		FROM @ProcessedNotification

		WHILE @Min <= @Max
		BEGIN
			INSERT INTO dbo.Queue_Email (
				FromAddress
				,ToAddress
				,CCAddress
				,BCCAddress
				,[Subject]
				,Body
				,DateCreated
				,IdSMTPConfig
				)
			SELECT a.Fromaddress
				,c.Email
				,a.CCEmailAddress
				,a.BCCEmailAddress
				,a.Subject
				,b.NotificationBody
				,Getdate()
				,a.IdSMTPConfig
			FROM Configuration_MkListingAutomation_NotificationTemplate a
			INNER JOIN MkListingAutomation mk ON a.IdWebsite = mk.IdWebsite
			INNER JOIN MkListingAutomation_Notification b ON mk.IdMkListingAutomation = b.IdMkListingAutomation
				AND b.IdNotificationType = a.IdNotificationType
			INNER JOIN AppUser c ON b.IdAppUser = c.IdAppUser
			WHERE b.IdMkListingAutomation = @Min
				AND b.IdNotificationType = @NotificationType

			UPDATE MkListingAutomation_Notification
			SET IdStatus = 1
			WHERE IdMkListingAutomation = @Min
				AND IdNotificationType = @NotificationType

			SELECT @Min = Min(IdMkListingAutomation)
			FROM @ProcessedNotification
			WHERE IdMkListingAutomation > @Min
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ProcessAutomationNotifications
	TO [crm]