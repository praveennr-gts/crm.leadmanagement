SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_ProcessFollowUpNotification] @IdWebsite INT
	,@IdAppUserContext INT
	,@FollowUpLeadTVP [FollowUpLeadTVP] READONLY
	,@Type VARCHAR(30)
AS
BEGIN
	DECLARE @IdAccountPrimary INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)
		,@AgentName VARCHAR(200)
		,@AgentEmail VARCHAR(200)
		,@LeadCount INT
		,@DailyEventVerbiage VARCHAR(500) = 'Your Follow Up List Is Ready'
		,@WeeklyEventVerbiage VARCHAR(500) = 'Don''t Miss The Opportunity To Follow Up'
		,@MonthlyEventVerbiage VARCHAR(500) = 'Attention: Follow Ups Needing Your Attention'
		,@EmailSubject VARCHAR(500)
		,@EmailBody VARCHAR(max)
		,@IdSMTPConfig INT = 0
		,@FollowUpSMS BIT
		,@FollowUpEmail BIT
		,@FollowUpCalendar BIT
		,@Date DATE
		,@LeadDetails VARCHAR(max)
		,@FromAddress VARCHAR(200) = 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,@AgentPhone VARCHAR(20)
		,@ClientContactDetailsUrl VARCHAR(500)
		,@TemplateHeaderLogo VARCHAR(500)
		,@IdAppUser INT
		,@ClientIdWebsite INT

	SELECT @IdAccountPrimary = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAgent = a.IdAgent
		,@AgentName = a.FirstName + ' ' + a.LastName
		,@FollowUpSMS = FollowUpSMS
		,@FollowUpEmail = FollowUpEmail
		,@FollowUpCalendar = FollowUpCalendar
		,@AgentEmail = a.Email
		,@AgentPhone = ISNULL(NULLIF(a.PrimaryPhone, ''), b.AgentPhoneMobile)
		,@IdAppUser = IdAppUser
	FROM vw_AppUser_AppUserContexts a
	INNER JOIN Cache_Agent b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE c.IdWebsite = @IdWebsite
		AND a.IdAppUserContext = @IdAppUserContext

	SELECT @ClientContactDetailsUrl = 'http://' + WebsiteUrl + '/ContactDetail/'
	FROM Configuration_AccountGroupCRMUrlAssociation
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccountPrimary
			OR IdAccount = 0
			)
			
	SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccountPrimary


	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
	FROM Configuration_Feature a
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccountPrimary
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	IF @FollowUpEmail = 1
		OR (
			@FollowUpSMS = 1
			AND @Type = 'Daily'
			)
	BEGIN
		IF @Type = 'Daily'
			SELECT TOP 1 @EmailSubject = Subject
				,@EmailBody = Body
				,@Date = CONVERT(DATE, GETDATE())
			FROM EmailTemplate
			WHERE (
					(
						IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @IdAccountPrimary
							OR IdAccount = 0
							)
						)
					OR (
						IdAccountGroup = 0
						AND IdAccount = 0
						)
					)
				AND Name = 'Your Follow Up List Daily'
				AND Active = 'Y'
			ORDER BY IdAccountGroup DESC
		ELSE IF @Type = 'Weekly'
			SELECT TOP 1 @EmailSubject = Subject
				,@EmailBody = Body
				,@Date = CONVERT(DATE, DATEADD(wk, DATEDIFF(wk, 6, GETDATE()), 0))
			FROM EmailTemplate
			WHERE (
					(
						IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @IdAccountPrimary
							OR IdAccount = 0
							)
						)
					OR (
						IdAccountGroup = 0
						AND IdAccount = 0
						)
					)
				AND Name = 'Your Follow Up List Weekly'
				AND Active = 'Y'
			ORDER BY IdAccountGroup DESC
		ELSE
			SELECT TOP 1 @EmailSubject = Subject
				,@EmailBody = Body
				,@Date = CONVERT(DATE, DATEADD(MONTH, DATEDIFF(MONTH, 0, GETDATE()) - 1, 0))
			FROM EmailTemplate
			WHERE (
					(
						IdAccountGroup = @IdAccountGroup
						AND (
							IdAccount = @IdAccountPrimary
							OR IdAccount = 0
							)
						)
					OR (
						IdAccountGroup = 0
						AND IdAccount = 0
						)
					)
				AND Name = 'Your Follow Up List Monthly'
				AND Active = 'Y'
			ORDER BY IdAccountGroup DESC

		SELECT @LeadCount = COUNT(*)
		FROM @FollowUpLeadTVP

		SELECT @IdSMTPConfig = IdSMTPConfig
		FROM Configuration_CustomSMTP
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				IdAccount = @IdAccountPrimary
				OR IdAccount = 0
				)

		SET @LeadDetails = '<font face="arial" size="2">' + '<table border="1" cellspacing = "0" cellpadding = "4" width = "100%">' + '<tr><td><b>Name</b></td><td><b>Status</b></td><td><b>Email</b></td><td><b>Phone</b></td></tr>'

		SELECT @LeadDetails = @LeadDetails + '<tr>' + '<td>' + '<a target="_blank" href="' + @ClientContactDetailsUrl + CONVERT(VARCHAR(20), ISNULL(CONVERT(VARCHAR, IdContact), '')) + '">' + Name + + '</a></td>' + '<td>' + ISNULL(StatusName, '') + '</td>' + '<td>' + ISNULL(Email, 'N/A') + '</td>' + '<td>' + ISNULL(Phone, '') + '</td>' + '</tr>'
		FROM @FollowUpLeadTVP

		SET @EmailSubject = CASE 
				WHEN @IdAccountGroup = 680
					THEN @EmailSubject + ' ' + CONVERT(VARCHAR, @Date)
				ELSE REPLACE(@EmailSubject, '{{Date}}', @Date)
				END
		SET @EmailBody = REPLACE(REPLACE(REPLACE(REPLACE(@EmailBody, '{{AgentName}}', @AgentName), '{{Number}}', CONVERT(VARCHAR, @LeadCount)), '{{LeadDetails}}', @LeadDetails), '{{TemplateHeaderLogo}}', @TemplateHeaderLogo)
	END

	--Disabling Followup  Email and SMS for all clients except cityhome
	IF @IdAccountGroup = 680
	BEGIN
		SET @FollowUpEmail = CASE 
				WHEN @FollowUpEmail = 1
					THEN 1
				ELSE 0
				END
		SET @FollowUpSMS = CASE 
				WHEN @FollowUpSMS = 1
					THEN 1
				ELSE 0
				END
	END
	ELSE
	BEGIN
		SET @FollowUpEmail = 0
		SET @FollowUpSMS = 0
	END

	IF @IdAccountGroup = 680
		AND @FollowUpEmail = 1
	BEGIN
		INSERT INTO dbo.FollowUpNotificationEmail (IdContact)
		SELECT A.IdContact
		FROM @FollowUpLeadTVP A
		LEFT JOIN dbo.FollowUpNotificationEmail B ON A.IdContact = B.IdContact
		WHERE B.IdContact IS NULL

		DROP TABLE

		IF EXISTS #JSON
			CREATE TABLE #JSON (
				LeadDetails VARCHAR(MAX)
				,Number VARCHAR(10)
				)

		INSERT INTO #JSON (
			LeadDetails
			,Number
			)
		SELECT @LeadDetails
			,@LeadCount

		DECLARE @NotificationData VARCHAR(MAX)
			,@IdNotificationType INT

		SET @NotificationData = (
				SELECT *
				FROM #JSON
				FOR JSON PATH
				)
		SET @NotificationData = REPLACE(REPLACE(@NotificationData, '[', ''), ']', '')

		IF @Type = 'Daily'
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE Description = 'Your Follow Up List Daily'

			INSERT INTO Queue_EmailNotification (
				IdNotificationType
				,ProcessStatus
				,Comments
				,IdAppUser
				,[Subject]
				,NotificationData
				)
			SELECT IdNotificationType = @IdNotificationType
				,ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				,Comments = 'Your Follow Up List Daily'
				,IdAppUser = @IdAppUser
				,[Subject] = @EmailSubject
				,NotificationData = @NotificationData
		END

		IF @Type = 'Weekly'
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE Description = 'Your Follow Up List Weekly'

			INSERT INTO Queue_EmailNotification (
				IdNotificationType
				,ProcessStatus
				,Comments
				,IdAppUser
				,[Subject]
				,NotificationData
				)
			SELECT IdNotificationType = @IdNotificationType
				,ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				,Comments = 'Your Follow Up List Weekly'
				,IdAppUser = @IdAppUser
				,[Subject] = @EmailSubject
				,NotificationData = @NotificationData
		END

		IF @Type = 'Monthly'
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE Description = 'Your Follow Up List Monthly'

			INSERT INTO Queue_EmailNotification (
				IdNotificationType
				,ProcessStatus
				,Comments
				,IdAppUser
				,[Subject]
				,NotificationData
				)
			SELECT IdNotificationType = @IdNotificationType
				,ProcessStatus = (
					SELECT IdEmailProcessStatus
					FROM Configuration_EmailProcessStatus
					WHERE [NAME] = 'ReadyToProcess'
					)
				,Comments = 'Your Follow Up List Monthly'
				,IdAppUser = @IdAppUser
				,[Subject] = @EmailSubject
				,NotificationData = @NotificationData
		END
	END

	IF @FollowUpEmail = 1
		AND ISNULL(@AgentEmail, '') <> ''
		AND @IdAccountGroup <> 680
		INSERT INTO Queue_Email (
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
			)
		VALUES (
			@FromAddress
			,''
			,@AgentEmail
			,''
			,''
			,@EmailSubject
			,@EmailBody
			,''
			,''
			,GETDATE()
			,@IdSMTPConfig
			)

	IF @FollowUpSMS = 1
		AND @Type = 'Daily'
		AND ISNULL(@AgentPhone, '') <> ''
		INSERT INTO Queue_SMS (
			IdAccountGroup
			,IdAccount
			,ToPhoneNumber
			,Body
			,Attachments
			,ProcessStatus
			,IdContact
			,IdAppUser
			,DateCreated
			)
		SELECT @IdAccountGroup
			,@IdAccountPrimary
			,@AgentPhone
			,@EmailBody
			,''
			,0
			,''
			,@IdAppUser
			,GETDATE()

	IF @FollowUpCalendar = 1
	BEGIN
		DECLARE @Tile VARCHAR(500)
			,@StartDate DATETIME
			,@EndDate DATETIME

		IF @Type = 'Daily'
			SELECT @Tile = @DailyEventVerbiage
				,@StartDate = GETDATE()
				,@EndDate = DATEADD(MINUTE, 30, GETDATE())
		ELSE IF @Type = 'Weekly'
			SELECT @Tile = @WeeklyEventVerbiage
				,@StartDate = GETDATE()
				,@EndDate = DATEADD(MINUTE, 30, GETDATE())
		ELSE
			SELECT @Tile = @MonthlyEventVerbiage
				,@StartDate = GETDATE()
				,@EndDate = DATEADD(MINUTE, 30, GETDATE())

		EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccountPrimary
			,@IdAgent = @IdAgent
			,@IdAppUserContext = @IdAppUserContext
			,@IdEventType = 10
			,@Title = @Tile
			,@Description = @Tile
			,@IsAllDay = 'N'
			,@StartDate = @StartDate
			,@EndDate = @EndDate
			,@IsPrivate = 'Y'
			,@Return = 0
	END
END
GO
GRANT EXEC
	ON [dbo].usp_ProcessFollowUpNotification
	TO [crm]
	
