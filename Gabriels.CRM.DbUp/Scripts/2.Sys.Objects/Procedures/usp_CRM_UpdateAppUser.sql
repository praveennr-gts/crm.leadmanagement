SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateAppUser] @Email VARCHAR(500) = NULL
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
	,@ContactEmail VARCHAR(500) = NULL
	,@ContactMobile VARCHAR(500) = NULL
	,@ContactWebsite VARCHAR(500) = NULL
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
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
		,@AuthenticationToken = AuthenticationToken
	FROM dbo.AppUser(NOLOCK)
	WHERE Email = @Email
		OR AuthenticationToken = @AuthenticationToken

	UPDATE dbo.AppUser
	SET [Password] = ISNULL(@Password, [Password])
		,FacebookUrl = ISNULL(@FacebookUrl, FacebookUrl)
		,TwitterUrl = ISNULL(@TwitterUrl, TwitterUrl)
		,LinkedInUrl = ISNULL(@LinkedInUrl, LinkedInUrl)
		,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, RealtorProfileUrl)
		,LeadRoutingEnabled = ISNULL(@LeadRoutingEnabled, LeadRoutingEnabled)
		,IdNotificationPreference = ISNULL(@IdNotificationPreference, IdNotificationPreference)
		,InstagramUrl = ISNULL(@InstagramUrl, InstagramUrl)
		,ContactEmail = ISNULL(@ContactEmail, ContactEmail)
		,ContactMobile = ISNULL(@ContactMobile, ContactMobile)
		,ContactWebsite = ISNULL(@ContactWebsite, ContactWebsite)
		,DateUpdated = GETDATE()
		,SalesGoal = @SalesGoal
		,RentalsGoal = @RentalsGoal
		,SalesCommissionGoal = @SalesCommissionGoal
		,RentalsCommissionGoal = @RentalsCommissionGoal
		,FollowUpSMS = ISNULL(@FollowUpSMS, FollowUpSMS)
		,FollowUpEmail = ISNULL(@FollowUpEmail, FollowUpEmail)
		,FollowUpCalendar = ISNULL(@FollowUpCalendar, FollowUpCalendar)
		,IncludeMyListingInDailyQuickLook = ISNULL(@IncludeMyListingInDailyQuickLook, IncludeMyListingInDailyQuickLook)
		,AuthorizeLoginAs = ISNULL(@AuthorizeLoginAs, AuthorizeLoginAs)
	WHERE AuthenticationToken = @AuthenticationToken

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
						THEN NULL
					ELSE ISNULL(@GoogleSyncRefreshToken, GoogleSyncRefreshToken)
					END
				,GoogleSyncAccessToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncAccessToken, GoogleSyncAccessToken)
					END
				,GoogleSyncExpirationDate = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncExpirationDate, GoogleSyncExpirationDate)
					END
				,GoogleSyncIdCalendar = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncIdCalendar, GoogleSyncIdCalendar)
					END
				,GoogleSyncCalendarLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncCalendarLastModifiedToken, GoogleSyncCalendarLastModifiedToken)
					END
				,GoogleSyncCalendarLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncCalendarLastSyncTimeStamp, GoogleSyncCalendarLastSyncTimeStamp)
					END
				,GoogleSyncContactFolderLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncContactsLastModifiedToken, GoogleSyncContactFolderLastModifiedToken)
					END
				,GoogleSyncContactsLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncContactsLastSyncTimeStamp, GoogleSyncContactsLastSyncTimeStamp)
					END
				,GoogleSyncIdContactFolder = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncIdContactFolder, GoogleSyncIdContactFolder)
					END
				,DateCreated = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GoogleSyncEnabledStartDate, DateCreated)
					END
				,GmailLastModifiedToken = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GmailLastModifiedToken, GmailLastModifiedToken)
					END
				,GmailLastSyncTimeStamp = CASE 
					WHEN @GoogleSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@GmailLastSyncTimeStamp, GmailLastSyncTimeStamp)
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
					ELSE ISNULL(@ExchangeSyncCalendarLastSyncTimeStamp, ExchangeSyncCalendarLastSyncTimeStamp)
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
					ELSE ISNULL(@ExchangeSyncContactFolderLastSyncTimeStamp, ExchangeSyncContactFolderLastSyncTimeStamp)
					END
				,ExchangeSyncSentMailFolderLastModifiedToken = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncSentMailFolderLastModifiedToken, ExchangeSyncSentMailFolderLastModifiedToken)
					END
				,ExchangeSyncSentMailFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncSentMailFolderLastSyncTimeStamp, ExchangeSyncSentMailFolderLastSyncTimeStamp)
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
					ELSE ISNULL(@ExchangeServerSyncCalendarLastSyncTimeStamp, ExchangeServerSyncCalendarLastSyncTimeStamp)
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
					ELSE ISNULL(@ExchangeServerSyncContactFolderLastSyncTimeStamp, ExchangeServerSyncContactFolderLastSyncTimeStamp)
					END
				,ExchangeServerSyncSentMailFolderLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncSentMailFolderLastModifiedToken, ExchangeServerSyncSentMailFolderLastModifiedToken)
					END
				,ExchangeServerSyncSentMailFolderLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncSentMailFolderLastSyncTimeStamp, ExchangeServerSyncSentMailFolderLastSyncTimeStamp)
					END				
				,ExchangeAutoSyncEnabled = ISNULL(@ExchangeAutoSyncEnabled, ExchangeAutoSyncEnabled)					
				,ExchangeSyncInboxLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncInboxLastModifiedToken, ExchangeSyncInboxLastModifiedToken)
					END
				,ExchangeSyncInboxLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeSyncInboxLastSyncTimeStamp, ExchangeSyncInboxLastSyncTimeStamp)
					END
				,ExchangeServerSyncInboxLastModifiedToken = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncInboxLastModifiedToken, ExchangeServerSyncInboxLastModifiedToken)
					END
				,ExchangeServerSyncInboxLastSyncTimeStamp = CASE 
					WHEN @ExchangeServerSyncEnabled = 0
						THEN NULL
					ELSE ISNULL(@ExchangeServerSyncInboxLastSyncTimeStamp, ExchangeServerSyncInboxLastSyncTimeStamp)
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