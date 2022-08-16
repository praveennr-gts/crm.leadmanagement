SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UnsubscribeCampaignEmail] @ValidationGuid VARCHAR(200)
	,@UnsubscribeIdAgent VARCHAR(50) = NULL
AS
BEGIN
	--------------------------------------
	-- Temporary Variables
	--------------------------------------
	DECLARE @IdCampaign INT
		,@IdContact INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@Email VARCHAR(200)
		,@Disclaimer VARCHAR(1000)
		,@Notification_IdAppuser INT
		,@Notification_IdLead INT
		,@Notification_IdAgent NVARCHAR(50)
		,@Notification_IdnotificationType INT

	IF (@ValidationGuid LIKE '%notification%')
	BEGIN

		SELECT @Notification_IdAppuser = IdAppuser
			,@Notification_IdLead = IdLead
			,@Notification_IdnotificationType = IdNotificationType
		FROM Queue_EmailNotification WITH (NOLOCK)
		WHERE PublicAccessToken = @ValidationGuid

		IF (ISNULL(@Notification_IdAppuser, '') <> '')
		BEGIN
			IF NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = @Notification_IdAppuser AND IdNotificationType = @Notification_IdnotificationType)
			BEGIN
				INSERT INTO [Configuration_UnsubscribedNotifications] (
					IdAppuser
					,IdNotificationType
					,PublicAccessToken
					,[DateCreated]
					,[Source]
					,[IdAgent]
					)
				SELECT @Notification_IdAppuser
					,@Notification_IdnotificationType
					,@ValidationGuid
					,GETDATE()
					,'Notification Link'
					,''
				END
			
		END
		ELSE
		BEGIN
			SET @Notification_IdAgent = (
					SELECT a.IdAgent
					FROM Contact a WITH (NOLOCK)
					INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
					WHERE b.Idlead = @Notification_IdLead
					)
			SET @Notification_IdAppuser = (
					SELECT DISTINCT IdAppuser
					FROM vw_AppUser_AppUserContexts
					WHERE IdAgent = @Notification_IdAgent
					)
			
			IF (ISNULL(@Notification_IdAppuser, '') <> '')
			BEGIN
				IF NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAppuser = @Notification_IdAppuser AND IdNotificationType = @Notification_IdnotificationType)
				BEGIN
				INSERT INTO [Configuration_UnsubscribedNotifications] (
					IdAppuser
					,IdNotificationType
					,PublicAccessToken
					,[DateCreated]
					,[Source]
					,[IdAgent]
					)
				SELECT @Notification_IdAppuser
					,@Notification_IdnotificationType
					,@ValidationGuid
					,GETDATE()
					,'Notification Link'
					,''
				END
			END
			ELSE
			BEGIN
				IF NOT EXISTS(SELECT TOP 1 1 FROM [Configuration_UnsubscribedNotifications] WHERE IdAgent = @Notification_IdAgent AND IdNotificationType = @Notification_IdnotificationType)
				BEGIN
				INSERT INTO [Configuration_UnsubscribedNotifications] (
					IdAppuser
					,IdNotificationType
					,PublicAccessToken
					,[DateCreated]
					,[Source]
					,[IdAgent]
					)
				SELECT ''
					,@Notification_IdnotificationType
					,@ValidationGuid
					,GETDATE()
					,'Notification Link'
					,@Notification_IdAgent
				END
			END
		END
	END
	ELSE
	BEGIN
		--------------------------------------
		-- Unsubscribe
		--------------------------------------
		SELECT @IdCampaign = IdCampaign
			,@IdContact = IdContact
		FROM dbo.CampaignEmail
		WHERE ValidationGuid = @ValidationGuid

		UPDATE dbo.CampaignEmail
		SET ValidationStatus = - 1
			,DateValidated = GETDATE()
		WHERE ValidationGuid = @ValidationGuid

		UPDATE dbo.Campaign
		SET Active = 'N'
		WHERE IdCampaign = @IdCampaign
			AND IdCampaignType = 10

		--Unsubscribe Contact from future emails
		IF ISNULL(@UnsubscribeIdAgent, '') = '' --If user choose to unsubscribe from the company, we will update IdEmailPreference as well
			UPDATE a
			SET SubscribedToEmails = 0
			FROM dbo.Contact a
			WHERE IdContact = @IdContact
				AND Active = 1

		--Add to Global Unsubscription List
		INSERT INTO dbo.Configuration_UnsubscribedEmails (
			IdWebsite
			,Email
			,DateCreated
			,IdAgent
			,[Source]
			)
		SELECT DISTINCT IdWebsite = b.IdWebSite
			,Email = ce.Email
			,DateCreated = GETDATE()
			,ISNULL(@UnsubscribeIdAgent, '')
			,'Email Link'
		FROM dbo.Contact a
		LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		INNER JOIN dbo.Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE a.IdContact = @IdContact
			AND a.Active = 1
			AND ISNULL(ce.Email, '') <> ''
			AND NOT EXISTS (
				SELECT *
				FROM dbo.Configuration_UnsubscribedEmails
				WHERE IdWebsite = b.IdWebsite
					AND Email = ce.Email
					AND ISNULL(IdAgent, '') = ISNULL(@UnsubscribeIdAgent, '')
				)

		--------------------------------------
		---- Update Signature
		----------------------------------------
		SELECT @Email = ce.Email
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@IdAgent = ISNULL(IdAgent, '')
		FROM dbo.Contact a
		LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		WHERE a.IdContact = @IdContact
			AND a.Active = 1

		--------------------------------------
		-- Return Email and Disclaimer
		--------------------------------------
		SELECT @Disclaimer = a.AccountName + ', ' + b.AccountAddress1 + ', ' + b.AccountAddressCity + ', ' + b.AccountAddressState + ' ' + b.AccountAddressZip + '.'
		FROM vw_Admin_Accounts a
		INNER JOIN [dbo].[Cache_Accounts_LocationInfo] b ON a.IdAccount = b.IdAccount
			AND a.IdAccountGroup = b.IdAccountGroup
		WHERE a.IdAccount = @IdAccount
			AND a.IdAccountGroup = @IdAccountGroup

		SELECT @Email AS Email
			,@Disclaimer AS Disclaimer
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UnsubscribeCampaignEmail
	TO [crm]