SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateAppUser
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateAppUser] @Email VARCHAR(500) = NULL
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
	,@ConfluenceHelpEnabled BIT = NULL
	,@IncludeMyListingInDailyQuickLook BIT = NULL
	,@GoogleSyncEnabled BIT = NULL
	,@ExchangeSyncEnabled BIT = NULL
	,@ExchangeSyncRefreshToken VARCHAR(500) = NULL
	,@ExchangeSyncAccessToken VARCHAR(500) = NULL
	,@ExchangeSyncExpirationDate DATETIME = NULL
	,@ExchangeServerSyncEnabled BIT = NULL
	,@ExchangeServerEmail VARCHAR(200) = NULL
	,@ExchangeServerLogin VARCHAR(200) = NULL
	,@ExchangeServer VARCHAR(200) = NULL
	,@ExchangeServerPassword VARCHAR(200) = NULL
	,@ExchangeServerSyncIdCalendar VARCHAR(500) = NULL
	,@ExchangeServerSyncCalendarLastModifiedToken VARCHAR(500) = NULL
	,@ExchangeServerSyncCalendarLastSyncTimeStamp DATETIME = NULL
	,@ExchangeServerSyncIdContactFolder VARCHAR(500) = NULL
	,@ExchangeServerSyncContactFolderLastModifiedToken VARCHAR(500) = NULL
	,@ExchangeServerSyncContactFolderLastSyncTimeStamp DATETIME = NULL
	,@ExchangeServerSyncSentMailFolderLastModifiedToken VARCHAR(500) = NULL
	,@ExchangeServerSyncSentMailFolderLastSyncTimeStamp DATETIME = NULL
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
		,ConfluenceHelpEnabled = ISNULL(@ConfluenceHelpEnabled, ConfluenceHelpEnabled)
		,IncludeMyListingInDailyQuickLook = ISNULL(@IncludeMyListingInDailyQuickLook, IncludeMyListingInDailyQuickLook)
	WHERE AuthenticationToken = @AuthenticationToken

	IF ISNULL(@ProfileImageUrl, '') <> ''
		IF EXISTS (
				SELECT 1
				FROM dbo.AppUser_ProfileInfo(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
			UPDATE dbo.AppUser_ProfileInfo
			SET ProfileImageUrl = @ProfileImageUrl
			WHERE IdAppUser = @IdAppUser
		ELSE
			INSERT INTO dbo.AppUser_ProfileInfo
			VALUES (
				@IdAppUser
				,@ProfileImageUrl
				)

	IF @GoogleSyncEnabled IS NOT NULL
		OR @GoogleSyncIdCalendar IS NOT NULL
		OR @GoogleSyncExpirationDate IS NOT NULL
		OR @GoogleSyncAccessToken IS NOT NULL
		OR @GoogleSyncCalendarLastModifiedToken IS NOT NULL
		OR @GoogleSyncCalendarLastSyncTimeStamp IS NOT NULL
		IF EXISTS (
				SELECT 1
				FROM dbo.AppUser_GoogleSync(NOLOCK)
				WHERE IdAppUser = @IdAppUser
				)
			UPDATE dbo.AppUser_GoogleSync
			SET GoogleSyncEnabled = ISNULL(@GoogleSyncEnabled, GoogleSyncEnabled)
				,GoogleSyncRefreshToken = ISNULL(@GoogleSyncRefreshToken, GoogleSyncRefreshToken)
				,GoogleSyncAccessToken = ISNULL(@GoogleSyncAccessToken, GoogleSyncAccessToken)
				,GoogleSyncExpirationDate = ISNULL(@GoogleSyncExpirationDate, GoogleSyncExpirationDate)
				,GoogleSyncIdCalendar = ISNULL(@GoogleSyncIdCalendar, GoogleSyncIdCalendar)
				,GoogleSyncCalendarLastModifiedToken = ISNULL(@GoogleSyncCalendarLastModifiedToken, GoogleSyncCalendarLastModifiedToken)
				,GoogleSyncCalendarLastSyncTimeStamp = ISNULL(@GoogleSyncCalendarLastSyncTimeStamp, GoogleSyncCalendarLastSyncTimeStamp)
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
				NULL
				,-- GoogleSyncContactFolderLastModifiedToken - varchar(500)
				ISNULL(@GoogleSyncCalendarLastSyncTimeStamp, @GoogleSyncCalendarLastSyncTimeStamp)
				)

	-- Assume Exchange Sync is on company level (that all email address are in the database)
	IF EXISTS (
			SELECT 1
			FROM dbo.AppUser_ExchangeSync(NOLOCK)
			WHERE IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE dbo.AppUser_ExchangeSync
		SET ExchangeSyncIdCalendar = ISNULL(@ExchangeSyncIdCalendar, ExchangeSyncIdCalendar)
			,ExchangeSyncCalendarLastModifiedToken = ISNULL(@ExchangeSyncCalendarLastModifiedToken, ExchangeSyncCalendarLastModifiedToken)
			,ExchangeSyncCalendarLastSyncTimeStamp = ISNULL(@ExchangeSyncCalendarLastSyncTimeStamp, ExchangeSyncCalendarLastSyncTimeStamp)
			,ExchangeSyncIdContactFolder = ISNULL(@ExchangeSyncIdContactFolder, ExchangeSyncIdContactFolder)
			,ExchangeSyncContactFolderLastModifiedToken = ISNULL(@ExchangeSyncContactFolderLastModifiedToken, ExchangeSyncContactFolderLastModifiedToken)
			,ExchangeSyncContactFolderLastSyncTimeStamp = ISNULL(@ExchangeSyncContactFolderLastSyncTimeStamp, ExchangeSyncContactFolderLastSyncTimeStamp)
			,ExchangeSyncSentMailFolderLastModifiedToken = ISNULL(@ExchangeSyncSentMailFolderLastModifiedToken, ExchangeSyncSentMailFolderLastModifiedToken)
			,ExchangeSyncSentMailFolderLastSyncTimeStamp = ISNULL(@ExchangeSyncSentMailFolderLastSyncTimeStamp, ExchangeSyncSentMailFolderLastSyncTimeStamp)
			,ExchangeSyncRefreshToken = ISNULL(@ExchangeSyncRefreshToken, ExchangeSyncRefreshToken)
			,ExchangeSyncExpirationDate = ISNULL(@ExchangeSyncExpirationDate, ExchangeSyncExpirationDate)
			,ExchangeServerSyncEnabled = ISNULL(@ExchangeServerSyncEnabled, ExchangeServerSyncEnabled)
			,ExchangeServerEmail = CASE WHEN @ExchangeServerSyncEnabled = 1 THEN @ExchangeServerEmail ELSE ISNULL(@ExchangeServerEmail, ExchangeServerEmail) END
			,ExchangeServerLogin = CASE WHEN @ExchangeServerSyncEnabled = 1 THEN @ExchangeServerLogin ELSE ISNULL(@ExchangeServerLogin, ExchangeServerLogin) END
			,ExchangeServer = CASE WHEN @ExchangeServerSyncEnabled = 1 THEN @ExchangeServer ELSE ISNULL(@ExchangeServer, ExchangeServer) END
			,ExchangeServerPassword = CASE WHEN @ExchangeServerSyncEnabled = 1 THEN @ExchangeServerPassword ELSE ISNULL(@ExchangeServerPassword, ExchangeServerPassword) END
			,ExchangeSyncEnabled = ISNULL(@ExchangeSyncEnabled, ExchangeSyncEnabled)
			,ExchangeSyncAccessToken = ISNULL(@ExchangeSyncAccessToken, ExchangeSyncAccessToken)
			,ExchangeServerSyncIdCalendar = ISNULL(@ExchangeServerSyncIdCalendar, ExchangeServerSyncIdCalendar)
			,ExchangeServerSyncCalendarLastModifiedToken = ISNULL(@ExchangeServerSyncCalendarLastModifiedToken, ExchangeServerSyncCalendarLastModifiedToken)
			,ExchangeServerSyncCalendarLastSyncTimeStamp = ISNULL(@ExchangeServerSyncCalendarLastSyncTimeStamp, ExchangeServerSyncCalendarLastSyncTimeStamp)
			,ExchangeServerSyncIdContactFolder = ISNULL(@ExchangeServerSyncIdContactFolder, ExchangeServerSyncIdContactFolder)
			,ExchangeServerSyncContactFolderLastModifiedToken = ISNULL(@ExchangeServerSyncContactFolderLastModifiedToken, ExchangeServerSyncContactFolderLastModifiedToken)
			,ExchangeServerSyncContactFolderLastSyncTimeStamp = ISNULL(@ExchangeServerSyncContactFolderLastSyncTimeStamp, ExchangeServerSyncContactFolderLastSyncTimeStamp)
			,ExchangeServerSyncSentMailFolderLastModifiedToken = ISNULL(@ExchangeServerSyncSentMailFolderLastModifiedToken, ExchangeServerSyncSentMailFolderLastModifiedToken)
			,ExchangeServerSyncSentMailFolderLastSyncTimeStamp = ISNULL(@ExchangeServerSyncSentMailFolderLastSyncTimeStamp, ExchangeServerSyncSentMailFolderLastSyncTimeStamp)
		WHERE IdAppUser = @IdAppUser;
	END
	ELSE
	BEGIN
		INSERT INTO AppUser_ExchangeSync(
			IdAppUser
			,ExchangeSyncEnabled
			,ExchangeSyncRefreshToken
			,ExchangeSyncAccessToken
			,ExchangeSyncExpirationDate
			,ExchangeServerSyncEnabled
			,ExchangeServerEmail
			,ExchangeServerLogin
			,ExchangeServer
			,ExchangeServerPassword)
		VALUES(
			@IdAppUser
			,@ExchangeSyncEnabled
			,@ExchangeSyncRefreshToken
			,@ExchangeSyncAccessToken
			,@ExchangeSyncExpirationDate
			,@ExchangeServerSyncEnabled
			,@ExchangeServerEmail
			,@ExchangeServerLogin
			,@ExchangeServer
			,@ExchangeServerPassword)
	END
	
	EXEC dbo.usp_Utility_GetAgentByAuthenticationToken @AuthenticationToken = @AuthenticationToken -- varchar(500)
		
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUser
	TO [crm]