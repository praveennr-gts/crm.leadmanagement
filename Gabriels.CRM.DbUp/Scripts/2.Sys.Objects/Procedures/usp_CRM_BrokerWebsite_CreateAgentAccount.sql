SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_CreateAgentAccount] @Email VARCHAR(500)
	,@FirstName VARCHAR(300)
	,@LastName VARCHAR(300)
	,@IdAgent VARCHAR(300)
	,@IdWebsite INT
AS
BEGIN
	DECLARE @IdAppUserContext INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdRole INT
		,@RoleName VARCHAR(100)
		,@Token VARCHAR(500)
		,@IdAppuser INT

	SET @Token = NEWID()

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts
			WHERE Email = @Email
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)
	BEGIN
		SELECT @IdAppuser = IdAppuser
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE Email = @Email
			AND IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		INSERT INTO dbo.Process_TempAuthenticationToken (
			IdAppUser
			,TempAuthenticationToken
			,DateExpired
			,Active
			)
		VALUES (
			@IdAppUser
			,@Token
			,DATEADD(MINUTE, 5, GETDATE())
			,'Y'
			)
	END
	ELSE
	BEGIN
		INSERT INTO Cache_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AccountHierarchy
			)
		SELECT 'Brokers'
			,@IdAccount
			,@IdAccountgroup
			,@IdWebsite
			,@IdAgent
			,@FirstName
			,@LastName
			,@Email
			,@AccountHierarchy

		INSERT INTO Cache_Agent_ContactInfo (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AccountHierarchy
			)
		SELECT 'Brokers'
			,@IdAccount
			,@IdAccountgroup
			,@IdWebsite
			,@IdAgent
			,@FirstName
			,@LastName
			,@Email
			,@AccountHierarchy

		SELECT @IdRole = IdRole
			,@RoleName = RoleName
		FROM Roles
		WHERE IdWebsite = 0
			AND RoleName = 'AgentWebsiteSubscriptionAgent'

		INSERT INTO [dbo].[AppUser] (
			[Email]
			,[FirstName]
			,[LastName]
			,[Password]
			,[DateCreated]
			,[AuthenticationToken]
			,[IdNotificationPreference]
			,[ContactEmail]
			,[AuthorizeLoginAs]
			,[Active]
			,[IsDataLinkCompleted]
			)
		SELECT [Email] = @Email
			,[FirstName] = @FirstName
			,[LastName] = @LastName
			,[Password] = CONVERT(VARCHAR(32), HashBytes('MD5', 'Velocity@123'), 2)
			,[DateCreated] = GETDATE()
			,[AuthenticationToken] = NEWID()
			,[IdNotificationPreference] = 3
			,[ContactEmail] = @Email
			,[AuthorizeLoginAs] = 1
			,[Active] = 'Y'
			,[IsDataLinkCompleted] = 1

		SET @IdAppUser = SCOPE_IDENTITY()

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			,[RecordType]
			,[AccountHierarchy]
			,IsActive
			)
		SELECT @IdAppUser
			,@IdAccountgroup
			,@IdAccount
			,@IdAgent
			,@RoleName
			,1
			,2
			,@AccountHierarchy
			,1

		SET @IdAppUserContext = SCOPE_IDENTITY()

		INSERT INTO AppUser_Context_Roles (
			IdAppUserContext
			,IdRole
			)
		SELECT @IdAppUserContext
			,@IdRole

		INSERT INTO dbo.Process_TempAuthenticationToken (
			IdAppUser
			,TempAuthenticationToken
			,DateExpired
			,Active
			)
		VALUES (
			@IdAppUser
			,@Token
			,DATEADD(MINUTE, 5, GETDATE())
			,'Y'
			)

		INSERT INTO BrokerWebsite_RefreshCacheAgent (
			IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,AccountHierarchy
			,DateCreated
			)
		SELECT @IdAccount
			,@IdAccountgroup
			,@IdWebsite
			,@IdAgent
			,@FirstName
			,@LastName
			,@Email
			,@AccountHierarchy
			,GETDATE()

		INSERT INTO AgentWebsite_HomePageTemplates (
			IdCategory
			,Title
			,PrimaryColor
			,SecondaryColor
			,TertiaryColor
			,AccentColor
			,PrimaryFont
			,SecondaryFont
			,UserTheme
			,IsCurrentTemplate
			,DateCreated
			,DateUpdated
			,DateActivated
			,PreviewImage
			,Sections
			,IdWebsite
			,IsDeleted
			,IdAppUser
			)
		SELECT IdCategory
			,Title
			,PrimaryColor
			,SecondaryColor
			,TertiaryColor
			,AccentColor
			,PrimaryFont
			,SecondaryFont
			,UserTheme
			,IsCurrentTemplate
			,DateCreated
			,DateUpdated
			,DateActivated
			,PreviewImage
			,Sections
			,@IdWebsite
			,IsDeleted
			,@IdAppuser
		FROM AgentWebsite_HomePageTemplates
		WHERE IdWebsite = @IdWebsite
			AND IdAppUser = 0
			AND IsCurrentTemplate = 1

		INSERT INTO AgentWebsite_CustomPage (
			IdAppUser
			,Title
			,TEXT
			,Enabled
			,LastUpdated
			,PreviewUrl
			,Uuid
			,Meta
			)
		SELECT @IdAppUser
			,Title
			,TEXT
			,Enabled
			,LastUpdated
			,PreviewUrl
			,Uuid
			,Meta
		FROM AgentWebsite_CustomPage_ByIdWebsite
		WHERE IdWebsite = @IdWebsite
			AND Enabled = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM AgentWebsite_PageManager_ByIdWebsite
				WHERE IdWebsite = @IdWebsite
				)
			AND NOT EXISTS (
				SELECT TOP 1 1
				FROM AgentWebsite_PageManager
				WHERE IdAppUser = @IdAppuser
				)
			INSERT INTO AgentWebsite_PageManager
			SELECT @IdAppuser
				,CurrentPages
				,0
			FROM AgentWebsite_PageManager_ByIdWebsite
			WHERE IdWebsite = @IdWebsite

		IF NOT EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsiteMediaCarousel_Slides
					WHERE IdAppuser = @IdAppuser
					)
				INSERT INTO AgentWebsiteMediaCarousel_Slides (
					IdSlide
					,IdListing
					,Title
					,Type
					,ImageURL
					,ClickThroughLink
					,VideoUrl
					,IdAppuser
					,Active
					,OrderNo
					,Location
					,SlideOrigin
					)
				SELECT IdSlide
					,IdListing
					,Title
					,Type
					,ImageURL
					,ClickThroughLink
					,VideoUrl
					,@IdAppuser
					,Active
					,OrderNo
					,Location
					,SlideOrigin
				FROM AgentWebsiteMediaCarousel_Slides_ByIdWebsite
				WHERE IdWebsite = @IdWebsite
					AND Active = 'Y'

			IF EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite
					WHERE IdWebsite = @IdWebsite
					)
				AND NOT EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsiteMediaCarousel_DisplayOption
					WHERE IdAppUser = @IdAppuser
					)
			BEGIN
				INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
					IdAppUser
					,ActiveMedia
					,Listing
					,Neighborhood
					,Custom
					,AutoActivate
					,AutoUpdateListings
					,UseMediaInRandomOrder
					,ListingSource
					)
				SELECT @IdAppuser
					,ActiveMedia
					,Listing
					,Neighborhood
					,Custom
					,AutoActivate
					,AutoUpdateListings
					,UseMediaInRandomOrder
					,ListingSource
				FROM AgentWebsiteMediaCarousel_DisplayOption_ByIdWebsite
				WHERE IdWebsite = @IdWebsite
			END
			ELSE IF NOT EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsiteMediaCarousel_DisplayOption
					WHERE IdAppUser = @IdAppuser
					)
			BEGIN
				INSERT INTO AgentWebsiteMediaCarousel_DisplayOption (
					IdAppUser
					,ActiveMedia
					,Listing
					,Neighborhood
					,Custom
					,AutoActivate
					,AutoUpdateListings
					,UseMediaInRandomOrder
					,ListingSource
					)
				SELECT @IdAppuser
					,'all'
					,'all'
					,'all'
					,'all'
					,1
					,1
					,0
					,'AgentListings'
			END
	END

	SELECT @Token AS Token
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_CreateAgentAccount
	TO [crm]
