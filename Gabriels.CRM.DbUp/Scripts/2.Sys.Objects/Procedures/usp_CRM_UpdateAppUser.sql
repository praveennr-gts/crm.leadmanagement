SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateAppUser] --@Email='1234@gmail.com',@UTCOffsetMinutes=-360
	@Email VARCHAR(500) = NULL
	,@Password VARCHAR(500) = NULL
	,@AuthenticationToken VARCHAR(500) = NULL
	,@FacebookUrl VARCHAR(500) = NULL
	,@TwitterUrl VARCHAR(500) = NULL
	,@LinkedInUrl VARCHAR(500) = NULL
	,@RealtorProfileUrl VARCHAR(500) = NULL
	,@GoogleSyncRefreshToken VARCHAR(500) = NULL
	,@GoogleSyncAccessToken VARCHAR(500) = NULL
	,@GoogleSyncExpirationDate VARCHAR(500) = NULL
	,@GoogleSyncIdCalendar VARCHAR(500) = NULL
	,@GoogleSyncCalendarLastModifiedToken VARCHAR(MAX) = NULL
	,@GoogleSyncCalendarLastSyncTimeStamp DATETIME = NULL
	,@ExchangeSyncIdCalendar VARCHAR(500) = NULL
	,@ExchangeSyncCalendarLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeSyncCalendarLastSyncTimeStamp DATETIME = NULL
	,@ExchangeSyncIdContactFolder VARCHAR(1000) = NULL
	,@ExchangeSyncContactFolderLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeSyncContactFolderLastSyncTimeStamp DATETIME = NULL
	,@ExchangeSyncSentMailFolderLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeSyncSentMailFolderLastSyncTimeStamp DATETIME = NULL
	,@LeadRoutingEnabled CHAR(1) = NULL
	,@IdNotificationPreference INT = NULL
	,@InstagramUrl VARCHAR(500) = NULL
	,@PrimaryEmail VARCHAR(500) = NULL
	,@PrimaryPhone VARCHAR(500) = NULL
	,@WebsiteName VARCHAR(500) = NULL
	,@ProfileImageUrl VARCHAR(MAX) = NULL
	,@SalesGoal DECIMAL(14, 2) = NULL
	,@RentalsGoal DECIMAL(14, 2) = NULL
	,@SalesCommissionGoal FLOAT = NULL
	,@RentalsCommissionGoal FLOAT = NULL
	,@FollowUpSMS BIT = NULL
	,@FollowUpEmail BIT = NULL
	,@FollowUpCalendar BIT = NULL
	,@IncludeMyListingInDailyQuickLook BIT = NULL
	,@GoogleSyncEnabled BIT = NULL
	,@ExchangeSyncEnabled BIT = NULL
	,@ExchangeSyncRefreshToken VARCHAR(MAX) = NULL
	,@ExchangeSyncAccessToken VARCHAR(500) = NULL
	,@ExchangeSyncExpirationDate DATETIME = NULL
	,@ExchangeServerSyncEnabled BIT = NULL
	,@ExchangeServerEmail VARCHAR(200) = NULL
	,@ExchangeServerLogin VARCHAR(200) = NULL
	,@ExchangeServer VARCHAR(200) = NULL
	,@ExchangeServerPassword VARCHAR(200) = NULL
	,@ExchangeServerSyncIdCalendar VARCHAR(500) = NULL
	,@ExchangeServerSyncCalendarLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeServerSyncCalendarLastSyncTimeStamp DATETIME = NULL
	,@ExchangeServerSyncIdContactFolder VARCHAR(500) = NULL
	,@ExchangeServerSyncContactFolderLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeServerSyncContactFolderLastSyncTimeStamp DATETIME = NULL
	,@ExchangeServerSyncSentMailFolderLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeServerSyncSentMailFolderLastSyncTimeStamp DATETIME = NULL
	,@GoogleSyncContactsLastModifiedToken VARCHAR(MAX) = NULL
	,@GoogleSyncContactsLastSyncTimeStamp DATETIME = NULL
	,@GoogleSyncIdContactFolder VARCHAR(500) = NULL
	,@AuthorizeLoginAs BIT = NULL
	,@GoogleSyncEnabledStartDate DATETIME = NULL
	,@GmailLastModifiedToken VARCHAR(500) = NULL
	,@GmailLastSyncTimeStamp DATETIME = NULL
	,@SyncType INT = NULL
	,@ProfileRoundelImageUrl VARCHAR(MAX) = NULL
	,@ExchangeAutoSyncEnabled BIT = NULL
	,@ExchangeSyncInboxLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeSyncInboxLastSyncTimeStamp DATETIME = NULL
	,@ExchangeServerSyncInboxLastModifiedToken VARCHAR(MAX) = NULL
	,@ExchangeServerSyncInboxLastSyncTimeStamp DATETIME = NULL
	,@AgentTitle [nvarchar] (100) = NULL
	,@AgentLogo [nvarchar] (300) = NULL
	,@Bio [nvarchar] (2000) = NULL
	,@SecondaryEmail [nvarchar] (300) = NULL
	,@YoutubeUrl [nvarchar] (300) = NULL
	,@VimeoUrl [nvarchar] (300) = NULL
	,@PinterestUrl [nvarchar] (300) = NULL
	,@Address1 [nvarchar] (200) = NULL
	,@Address2 [nvarchar] (200) = NULL
	,@Country [nvarchar] (200) = NULL
	,@State [nvarchar] (200) = NULL
	,@City [nvarchar] (200) = NULL
	,@Neighborhood [nvarchar] (200) = NULL
	,@Zip [nvarchar] (200) = NULL
	,@ProfileVideos ProfileVideoTVP READONLY
	,@UTCOffsetMinutes INT = NULL
	,@SecondaryPhone VARCHAR(500) = NULL
	,@PrimaryPhoneType INT = NULL
	,@SecondaryPhoneType INT = NULL
	,@Testimonials TestimonialTVP READONLY
	,@Press PressTVP READONLY
	,@ServiceAreas ServiceAreaTVP READONLY
	,@IdWebsite INT = NULL
	,@IsMainUpdate BIT = 0
	,@StripeCustomerId VARCHAR(200) = NULL
	,@StripeDefaultPaymentMethodId VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdAppUser INT
		,@ContactEmail VARCHAR(200)
		,@IsEmailSESVerfied BIT = NULL
		,@EnableGoogleEmailSync BIT = 0
		,@ExistingIsEmailSESVerfied BIT = 0
		,@IdAccountGroup INT
		,@RecordType INT
		,@ExistingSESVerifiedEmail VARCHAR(500) = NULL
		,@IdAppUserContext INT
		,@IdUINotificationType IntTVP

	IF ISNULL(@AuthenticationToken, '') <> ''
	BEGIN
		SELECT @IdAppUser = IdAppUser
			,@AuthenticationToken = AuthenticationToken
			,@ContactEmail = ContactEmail
			,@ExistingIsEmailSESVerfied = IsEmailSESVerfied
		FROM vw_AppUser_AppUserContexts
		WHERE DefaultContext = 1
			AND AuthenticationToken = @AuthenticationToken
	END
	ELSE
	BEGIN
		SELECT @IdAppUser = IdAppUser
			,@AuthenticationToken = AuthenticationToken
			,@ContactEmail = ContactEmail
			,@ExistingIsEmailSESVerfied = IsEmailSESVerfied
		FROM vw_AppUser_AppUserContexts a
		INNER JOIN Cache_ParentAccounts cp ON a.IdAccountGroup = cp.IdAccountGroup
			AND a.IdAccount = cp.IdAccount
		WHERE (
				cp.IdWebsite = @IdWebsite
				OR ISNULL(@IdWebsite, 0) = 0
				)
			AND DefaultContext = 1
			AND Email = @Email
	END

	SELECT @EnableGoogleEmailSync = ISNULL(a.EnableGoogleEmailSync, 0)
		,@IdAccountGroup = c.IdAccountGroup
		,@RecordType = c.RecordType
		,@IdAppUserContext = c.IdAppUserContext
	FROM Configuration_Website_Settings a
	INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Contexts c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE c.IsActive = 1
		AND c.IdAppUser = @IdAppUser

	IF ISNULL(@ContactEmail, '') <> ISNULL(@PrimaryEmail, '')
	BEGIN
		SET @IsEmailSESVerfied = 0

		IF @IdAccountGroup = 680
			AND @RecordType = 2
			AND ISNULL(@PrimaryEmail, '') <> ''
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM Payments_Logs
					WHERE IdAppUser = @IdAppUser
						AND IdPaymentType = 4
						AND SubscriptionEndDate > GETDATE()
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM Configuration_UINotification
						WHERE IdWebsite = 680
							AND IdUINotificationType = 6
						)
				BEGIN
					INSERT INTO @IdUINotificationType
					SELECT 6

					EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
						,@IdUINotificationType = @IdUINotificationType
				END
			END
			ELSE
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM Configuration_UINotification
						WHERE IdWebsite = 680
							AND IdUINotificationType = 5
						)
				BEGIN
					INSERT INTO @IdUINotificationType
					SELECT 5

					EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
						,@IdUINotificationType = @IdUINotificationType
				END
			END

			IF ISNULL(@ContactEmail, '') <> ''
				AND @ExistingIsEmailSESVerfied = 1
				SET @ExistingSESVerifiedEmail = @ContactEmail
		END
	END

	IF @IdAccountGroup = 680
		AND @RecordType = 2
		AND EXISTS (
			SELECT TOP 1 1
			FROM NotificationType
			WHERE [Description] = 'AgentProfileUpdated'
			)
	BEGIN
		DECLARE @UpdateAgentProfileIdNotificationType INT

		SELECT @UpdateAgentProfileIdNotificationType = IdNotificationType
		FROM NotificationType
		WHERE [Description] = 'AgentProfileUpdated'

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @UpdateAgentProfileIdNotificationType
			,@Comments = 'Updated Agent Profile'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = 'The Free Account'
	END

	UPDATE dbo.AppUser
	SET [Password] = ISNULL(@Password, [Password])
		,FacebookUrl = ISNULL(@FacebookUrl, FacebookUrl)
		,TwitterUrl = ISNULL(@TwitterUrl, TwitterUrl)
		,LinkedInUrl = ISNULL(@LinkedInUrl, LinkedInUrl)
		,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, RealtorProfileUrl)
		,LeadRoutingEnabled = ISNULL(@LeadRoutingEnabled, LeadRoutingEnabled)
		,IdNotificationPreference = ISNULL(@IdNotificationPreference, IdNotificationPreference)
		,InstagramUrl = ISNULL(@InstagramUrl, InstagramUrl)
		,ContactEmail = ISNULL(@PrimaryEmail, ContactEmail)
		,PrimaryPhone = ISNULL(@PrimaryPhone, PrimaryPhone)
		,ContactWebsite = ISNULL(@WebsiteName, ContactWebsite)
		,DateUpdated = GETDATE()
		,SalesGoal = ISNULL(@SalesGoal, SalesGoal)
		,RentalsGoal = ISNULL(@RentalsGoal, RentalsGoal)
		,SalesCommissionGoal = ISNULL(@SalesCommissionGoal, SalesCommissionGoal)
		,RentalsCommissionGoal = ISNULL(@RentalsCommissionGoal, RentalsCommissionGoal)
		,FollowUpSMS = ISNULL(@FollowUpSMS, FollowUpSMS)
		,FollowUpEmail = ISNULL(@FollowUpEmail, FollowUpEmail)
		,FollowUpCalendar = ISNULL(@FollowUpCalendar, FollowUpCalendar)
		,IncludeMyListingInDailyQuickLook = ISNULL(@IncludeMyListingInDailyQuickLook, IncludeMyListingInDailyQuickLook)
		,AuthorizeLoginAs = ISNULL(@AuthorizeLoginAs, AuthorizeLoginAs)
		,AgentTitle = ISNULL(@AgentTitle, AgentTitle)
		,AgentLogo = ISNULL(@AgentLogo, AgentLogo)
		,Bio = ISNULL(@Bio, Bio)
		,SecondaryEmail = ISNULL(@SecondaryEmail, SecondaryEmail)
		,YoutubeUrl = ISNULL(@YoutubeUrl, YoutubeUrl)
		,VimeoUrl = ISNULL(@VimeoUrl, VimeoUrl)
		,PinterestUrl = ISNULL(@PinterestUrl, PinterestUrl)
		,IsEmailSESVerfied = ISNULL(@IsEmailSESVerfied, IsEmailSESVerfied)
		,ExistingSESVerifiedEmail = ISNULL(@ExistingSESVerifiedEmail, ExistingSESVerifiedEmail)
		,SecondaryPhone = ISNULL(@SecondaryPhone, SecondaryPhone)
		,PrimaryPhoneType = ISNULL(@PrimaryPhoneType, PrimaryPhoneType)
		,SecondaryPhoneType = ISNULL(@SecondaryPhoneType, SecondaryPhoneType)
		,StripeCustomerId = ISNULL(@StripeCustomerId, StripeCustomerId)
		,StripeDefaultPaymentMethodId = ISNULL(@StripeDefaultPaymentMethodId, StripeDefaultPaymentMethodId)
	WHERE AuthenticationToken = @AuthenticationToken

	--IF ISNULL(@Password,'')<>'' AND @IdAccountGroup=10
	--EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 68
	--,@Comments ='Password Updated'
	--,@IdAppUserContext =@IdAppUserContext
	--,@NotificationData = NULL
	IF ISNULL(@Password, '') <> ''
	BEGIN
		UPDATE TokenRequest
		SET Active = 0
		WHERE Email = @Email
			AND Active = 1
	END

	IF EXISTS (
			SELECT 1
			FROM Appuser_Addresses
			WHERE IdAppuser = @IdAppuser
			)
	BEGIN
		UPDATE AppUser_Addresses
		SET Address1 = ISNULL(@Address1, Address1)
			,Address2 = ISNULL(@Address2, Address2)
			,Country = ISNULL(@Country, Country)
			,[State] = ISNULL(@State, [State])
			,City = ISNULL(@City, City)
			,Neighborhood = ISNULL(@Neighborhood, Neighborhood)
			,Zip = ISNULL(@Zip, Zip)
		WHERE IdAppuser = @IdAppuser
	END
	ELSE
	BEGIN
		INSERT INTO AppUser_Addresses (
			IdAppuser
			,Address1
			,Address2
			,Country
			,[State]
			,City
			,Neighborhood
			,Zip
			)
		SELECT @IdAppUser
			,@Address1
			,@Address2
			,@Country
			,@State
			,@City
			,@Neighborhood
			,@Zip
	END

	IF @IsMainUpdate = 1
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM AppUser_ProfileVideo
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			DELETE
			FROM AppUser_ProfileVideo
			WHERE IdAppUser = @IdAppUser
		END

		INSERT INTO AppUser_ProfileVideo (
			IdAppUser
			,[IdLanguage]
			,[Title]
			,[PreviewImage]
			,[VideoUrl]
			)
		SELECT @IdAppUser
			,[IdLanguage]
			,[Title]
			,[PreviewImage]
			,[VideoUrl]
		FROM @ProfileVideos

		IF EXISTS (
				SELECT TOP 1 1
				FROM AppUser_Testimonials
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			DELETE
			FROM AppUser_Testimonials
			WHERE IdAppUser = @IdAppUser
		END

		INSERT INTO AppUser_Testimonials (
			IdAppuser
			,[Name]
			,DateCreated
			,[Comment]
			,[Id]
			)
		SELECT @IdAppUser
			,[Name]
			,DateCreated
			,[Comment]
			,[Id]
		FROM @Testimonials

		IF EXISTS (
				SELECT TOP 1 1
				FROM AppUser_Press
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			DELETE
			FROM AppUser_Press
			WHERE IdAppUser = @IdAppUser
		END

		INSERT INTO AppUser_Press (
			IdAppuser
			,Title
			,[Image]
			,[Description]
			,[Source]
			,[Url]
			,[DateCreated]
			,[Id]
			)
		SELECT @IdAppuser
			,Title
			,[Image]
			,[Description]
			,[Source]
			,[Url]
			,[DateCreated]
			,[Id]
		FROM @Press

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM AppUser_ServiceAreas
				WHERE IdAppUser = @IdAppUser
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM @ServiceAreas
				)
			UPDATE AgentWebsite_PageManager
			SET AreServiceAreaNodesValid = 0
			WHERE IdAppUser = @IdAppUser

		IF EXISTS (
				SELECT TOP 1 1
				FROM AppUser_ServiceAreas
				WHERE IdAppUser = @IdAppUser
					AND IdRegion NOT IN (
						SELECT [IdRegion]
						FROM @ServiceAreas
						)
				)
			UPDATE AgentWebsite_PageManager
			SET AreServiceAreaNodesValid = 0
			WHERE IdAppUser = @IdAppUser

		IF EXISTS (
				SELECT TOP 1 1
				FROM @ServiceAreas
				WHERE IdRegion NOT IN (
						SELECT [IdRegion]
						FROM AppUser_ServiceAreas
						WHERE IdAppUser = @IdAppUser
						)
				)
			UPDATE AgentWebsite_PageManager
			SET AreServiceAreaNodesValid = 0
			WHERE IdAppUser = @IdAppUser

		IF EXISTS (
				SELECT TOP 1 1
				FROM AppUser_ServiceAreas
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			DELETE
			FROM AppUser_ServiceAreas
			WHERE IdAppUser = @IdAppUser
		END

		INSERT INTO AppUser_ServiceAreas (
			IdAppuser
			,[Priority]
			,[IdRegion]
			,[IdRegionsFull]
			,[Location]
			)
		SELECT @IdAppuser
			,[Priority]
			,[IdRegion]
			,[IdRegionsFull]
			,[Location]
		FROM @ServiceAreas

		IF ISNULL(@ProfileImageUrl, '') <> ''
		BEGIN
			IF EXISTS (
					SELECT 1
					FROM dbo.AppUser_ProfileInfo(NOLOCK)
					WHERE IdAppUser = @IdAppUser
					)
				UPDATE dbo.AppUser_ProfileInfo
				SET ProfileImageUrl = @ProfileImageUrl
				WHERE IdAppUser = @IdAppUser
			ELSE
				INSERT INTO dbo.AppUser_ProfileInfo (
					IdAppUser
					,ProfileImageUrl
					)
				VALUES (
					@IdAppUser
					,@ProfileImageUrl
					)
		END
		ELSE
		BEGIN
			DELETE
			FROM AppUser_ProfileInfo
			WHERE IdAppUser = @IdAppUser
		END
	END

	IF ISNULL(@ProfileRoundelImageUrl, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.AppUser_ProfileInfo(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
			UPDATE dbo.AppUser_ProfileInfo
			SET ProfileRoundelImageUrl = @ProfileRoundelImageUrl
			WHERE IdAppUser = @IdAppUser
		ELSE
			INSERT INTO dbo.AppUser_ProfileInfo (
				IdAppUser
				,ProfileRoundelImageUrl
				)
			VALUES (
				@IdAppUser
				,@ProfileRoundelImageUrl
				)
	END

	IF @UTCOffsetMinutes IS NOT NULL
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.AppUser_Features(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			UPDATE AppUser_Features
			SET UTCOffsetMinutes = @UTCOffsetMinutes
			WHERE IdAppUser = @IdAppUser
		END
		ELSE
		BEGIN
			INSERT INTO AppUser_Features (
				IdAppUser
				,UTCOffsetMinutes
				)
			VALUES (
				@IdAppUser
				,@UTCOffsetMinutes
				)
		END
	END

	IF ISNULL(@IdAppUser, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM dbo.AppUser_GoogleSync(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
			UPDATE dbo.AppUser_GoogleSync
			SET GoogleSyncEnabled = ISNULL(@GoogleSyncEnabled, GoogleSyncEnabled)
				,GoogleSyncRefreshToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncRefreshToken
					ELSE ISNULL(@GoogleSyncRefreshToken, GoogleSyncRefreshToken)
					END
				,GoogleSyncAccessToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncAccessToken
					ELSE ISNULL(@GoogleSyncAccessToken, GoogleSyncAccessToken)
					END
				,GoogleSyncExpirationDate = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncExpirationDate
					ELSE ISNULL(@GoogleSyncExpirationDate, GoogleSyncExpirationDate)
					END
				,GoogleSyncIdCalendar = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncIdCalendar
					ELSE ISNULL(@GoogleSyncIdCalendar, GoogleSyncIdCalendar)
					END
				,GoogleSyncCalendarLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncCalendarLastModifiedToken
					ELSE ISNULL(@GoogleSyncCalendarLastModifiedToken, GoogleSyncCalendarLastModifiedToken)
					END
				,GoogleSyncCalendarLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncCalendarLastSyncTimeStamp
					ELSE ISNULL(CASE 
								WHEN ISNULL(@GoogleSyncCalendarLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, GoogleSyncCalendarLastSyncTimeStamp)
					END
				,GoogleSyncContactFolderLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncContactFolderLastModifiedToken
					ELSE ISNULL(@GoogleSyncContactsLastModifiedToken, GoogleSyncContactFolderLastModifiedToken)
					END
				,GoogleSyncContactsLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncContactsLastSyncTimeStamp
					ELSE ISNULL(CASE 
								WHEN ISNULL(@GoogleSyncContactsLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, GoogleSyncContactsLastSyncTimeStamp)
					END
				,GoogleSyncIdContactFolder = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GoogleSyncIdContactFolder
					ELSE ISNULL(@GoogleSyncIdContactFolder, GoogleSyncIdContactFolder)
					END
				,DateCreated = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN DateCreated
					ELSE ISNULL(@GoogleSyncEnabledStartDate, DateCreated)
					END
				,GmailLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GmailLastModifiedToken
					ELSE ISNULL(@GmailLastModifiedToken, GmailLastModifiedToken)
					END
				,GmailLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN GmailLastSyncTimeStamp
					ELSE ISNULL(CASE 
								WHEN ISNULL(@GmailLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, GmailLastSyncTimeStamp)
					END
			WHERE IdAppUser = @IdAppUser
		ELSE
			INSERT INTO dbo.AppUser_GoogleSync (
				IdAppUser
				,GoogleSyncEnabled
				,GoogleSyncRefreshToken
				,GoogleSyncAccessToken
				,GoogleSyncExpirationDate
				,GoogleSyncIdCalendar
				,GoogleSyncCalendarLastModifiedToken
				,GoogleSyncIdContactFolder
				,GoogleSyncContactFolderLastModifiedToken
				,GoogleSyncCalendarLastSyncTimeStamp
				,GoogleSyncContactsLastSyncTimeStamp
				,DateCreated
				,GmailLastModifiedToken
				,GmailLastSyncTimeStamp
				,EnableEmailSync
				)
			VALUES (
				@IdAppUser
				,-- IdAppUser - int
				@GoogleSyncEnabled
				,-- GoogleSyncEnabled
				@GoogleSyncRefreshToken
				,-- GoogleSyncRefreshToken - varchar(500)
				@GoogleSyncAccessToken
				,-- GoogleSyncAccessToken - varchar(500)
				@GoogleSyncExpirationDate
				,-- GoogleSyncExpirationDate - datetime
				''
				,-- GoogleSyncIdCalendar - varchar(500)
				NULL
				,-- GoogleSyncCalendarLastModifiedToken - varchar(500)
				''
				,-- GoogleSyncIdContactFolder - varchar(500)
				@GoogleSyncContactsLastModifiedToken
				,-- GoogleSyncContactFolderLastModifiedToken - varchar(500)
				ISNULL(@GoogleSyncCalendarLastSyncTimeStamp, @GoogleSyncCalendarLastSyncTimeStamp)
				,@GoogleSyncContactsLastSyncTimeStamp
				,@GoogleSyncEnabledStartDate
				,@GmailLastModifiedToken
				,@GmailLastSyncTimeStamp
				,@EnableGoogleEmailSync
				)
	END

	-- Assume Exchange Sync is on company level (that all email address are in the database)
	IF ISNULL(@IdAppUser, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT 1
				FROM dbo.AppUser_ExchangeSync(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
		BEGIN
			UPDATE dbo.AppUser_ExchangeSync
			SET ExchangeSyncEnabled = ISNULL(@ExchangeSyncEnabled, ExchangeSyncEnabled)
				,ExchangeSyncIdCalendar = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncIdCalendar, ExchangeSyncIdCalendar)
					END
				,ExchangeSyncCalendarLastModifiedToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncCalendarLastModifiedToken, ExchangeSyncCalendarLastModifiedToken)
					END
				,ExchangeSyncCalendarLastSyncTimeStamp = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeSyncCalendarLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeSyncCalendarLastSyncTimeStamp)
					END
				,ExchangeSyncIdContactFolder = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncIdContactFolder, ExchangeSyncIdContactFolder)
					END
				,ExchangeSyncContactFolderLastModifiedToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncContactFolderLastModifiedToken, ExchangeSyncContactFolderLastModifiedToken)
					END
				,ExchangeSyncContactFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeSyncContactFolderLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeSyncContactFolderLastSyncTimeStamp)
					END
				,ExchangeSyncSentMailFolderLastModifiedToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncSentMailFolderLastModifiedToken, ExchangeSyncSentMailFolderLastModifiedToken)
					END
				,ExchangeSyncSentMailFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeSyncSentMailFolderLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeSyncSentMailFolderLastSyncTimeStamp)
					END
				,ExchangeSyncAccessToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncAccessToken, ExchangeSyncAccessToken)
					END
				,ExchangeSyncRefreshToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncRefreshToken, ExchangeSyncRefreshToken)
					END
				,ExchangeSyncExpirationDate = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncExpirationDate, ExchangeSyncExpirationDate)
					END
				,ExchangeServerSyncEnabled = ISNULL(@ExchangeServerSyncEnabled, ExchangeServerSyncEnabled)
				,ExchangeServerEmail = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerEmail, ExchangeServerEmail)
					END
				,ExchangeServerLogin = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerLogin, ExchangeServerLogin)
					END
				,ExchangeServer = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServer, ExchangeServer)
					END
				,ExchangeServerPassword = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerPassword, ExchangeServerPassword)
					END
				,ExchangeServerSyncIdCalendar = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncIdCalendar, ExchangeServerSyncIdCalendar)
					END
				,ExchangeServerSyncCalendarLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncCalendarLastModifiedToken, ExchangeServerSyncCalendarLastModifiedToken)
					END
				,ExchangeServerSyncCalendarLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeServerSyncCalendarLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeServerSyncCalendarLastSyncTimeStamp)
					END
				,ExchangeServerSyncIdContactFolder = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncIdContactFolder, ExchangeServerSyncIdContactFolder)
					END
				,ExchangeServerSyncContactFolderLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncContactFolderLastModifiedToken, ExchangeServerSyncContactFolderLastModifiedToken)
					END
				,ExchangeServerSyncContactFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeServerSyncContactFolderLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeServerSyncContactFolderLastSyncTimeStamp)
					END
				,ExchangeServerSyncSentMailFolderLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncSentMailFolderLastModifiedToken, ExchangeServerSyncSentMailFolderLastModifiedToken)
					END
				,ExchangeServerSyncSentMailFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeServerSyncSentMailFolderLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeServerSyncSentMailFolderLastSyncTimeStamp)
					END
				,ExchangeAutoSyncEnabled = ISNULL(@ExchangeAutoSyncEnabled, ExchangeAutoSyncEnabled)
				,ExchangeSyncInboxLastModifiedToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncInboxLastModifiedToken, ExchangeSyncInboxLastModifiedToken)
					END
				,ExchangeSyncInboxLastSyncTimeStamp = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeSyncInboxLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeSyncInboxLastSyncTimeStamp)
					END
				,ExchangeServerSyncInboxLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncInboxLastModifiedToken, ExchangeServerSyncInboxLastModifiedToken)
					END
				,ExchangeServerSyncInboxLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(CASE 
								WHEN ISNULL(@ExchangeServerSyncInboxLastSyncTimeStamp, '') <> ''
									THEN GETDATE()
								END, ExchangeServerSyncInboxLastSyncTimeStamp)
					END
			WHERE IdAppUser = @IdAppUser;
		END
		ELSE
		BEGIN
			INSERT INTO AppUser_ExchangeSync (
				IdAppUser
				,ExchangeSyncEnabled
				,ExchangeSyncRefreshToken
				,ExchangeSyncAccessToken
				,ExchangeSyncExpirationDate
				)
			VALUES (
				@IdAppUser
				,@ExchangeSyncEnabled
				,@ExchangeSyncRefreshToken
				,@ExchangeSyncAccessToken
				,@ExchangeSyncExpirationDate
				)
		END
	END

	EXEC dbo.usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken = @AuthenticationToken -- varchar(500)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUser
	TO [crm]