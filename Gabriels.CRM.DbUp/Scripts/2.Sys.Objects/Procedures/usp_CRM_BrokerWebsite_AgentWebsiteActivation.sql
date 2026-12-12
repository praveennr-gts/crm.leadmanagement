SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_AgentWebsiteActivation] @IdWebsite INT
	,@IdAgent VARCHAR(300)
	,@IsTeam BIT = 0
	,@Email VARCHAR(500) = NULL
	,@FirstName VARCHAR(300) = NULL
	,@LastName VARCHAR(300) = NULL
AS
BEGIN
	DECLARE @IdRole INT
		,@IdAppuser INT
		---,@Email VARCHAR(200)
		,@Token VARCHAR(500)
		,@IdAccountgroup INT
		,@WebsiteUrl VARCHAR(500)
		,@IdAppuserContext INT

	SELECT @IdRole = IdRole
	FROM Roles
	WHERE IdWebsite = 0
		AND RoleName = 'AgentWebsiteSubscriptionAgent'

	IF EXISTS (
			SELECT TOP 1 1
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = @IdAgent
			)
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM BrokerWebsite_AgentWebsiteCreatedLog
				WHERE IdWebsite = @IdWebsite
					AND IdAgent = @IdAgent
				)
		BEGIN
			INSERT INTO BrokerWebsite_AgentWebsiteCreatedLog (
				IdWebsite
				,IdAgent
				,IsTeam
				)
			SELECT @IdWebsite
				,@IdAgent
				,@IsTeam
		END

		SET @Email = (
				SELECT TOP 1 AgentEmail
				FROM Cache_Agent WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdAgent = @IdAgent
				)
		SET @IdAccountgroup = (
				SELECT TOP 1 IdAccountgroup
				FROM Cache_Agent WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdAgent = @IdAgent
				)
		SET @WebsiteUrl = (
				SELECT TOP 1 WebsiteUrl
				FROM Configuration_AccountGroupCRMUrlAssociation WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
				)

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Appuser WITH (NOLOCK)
				WHERE Email = @Email
					AND Active = 'Y'
				)
		BEGIN
			INSERT INTO Appuser (
				Email
				,Firstname
				,Lastname
				,[Password]
				,DAtecreated
				,AuthenticationToken
				,Active
				,Leadroutingenabled
				,IdnotificationPreference
				,DateUpdated
				,FacebookUrl
				,TwitterUrl
				,LinkedInUrl
				,InstagramUrl
				,YoutubeUrl
				,PinterestUrl
				,PrimaryPhone
				,SecondaryPhone
				,AgentWebsiteUrl
				,AgentWebsiteLastPublishedDate
				)
			SELECT TOP 1 A.AgentEmail
				,A.AgentNameFirst
				,A.AgentNameLast
				,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'Velocity@123'), 2))
				,GETDATE()
				,NEWID()
				,'Y'
				,'Y'
				,1
				,GETDATE()
				,B.FacebookUrl
				,B.TwitterUrl
				,B.LinkedInUrl
				,B.InstagramUrl
				,B.YoutubeUrl
				,B.PinterestUrl
				,A.AgentPhonePrimary
				,A.AgentPhoneMobile
				,'https://' + REPLACE(LOWER(A.AgentNameFirst + A.AgentNameLast), ' ', '') + '.' + @WebsiteUrl
				,GETDATE()
			FROM Cache_Agent A WITH (NOLOCK)
			LEFT JOIN Cache_Agent_ContactInfo B ON A.IdWebsite = B.IdWebsite
				AND A.IdAgent = B.IdAgent
			WHERE A.IdWebsite = @IdWebsite
				AND A.IdAgent = @IdAgent

			SET @IdAppuser = SCOPE_IDENTITY()

			INSERT INTO AppUser_Contexts (
				IdAppuser
				,IdAccountgroup
				,IdAccount
				,IdAgent
				,Name
				,AccountHierarchy
				,RecordType
				,IsDefault
				,IsActive
				)
			SELECT TOP 1 @IdAppuser
				,IdAccountgroup
				,IdAccount
				,IdAgent
				,'AgentWebsiteSubscriptionAgent'
				,AccountHierarchy
				,2
				,1
				,1
			FROM Cache_Agent WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdAgent = @IdAgent

			INSERT INTO AppUser_Context_Roles (
				IdAppuserContext
				,IdRole
				)
			SELECT IdAppuserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppuser

			SET @Token = NEWID()

			INSERT INTO AppUser_TemporaryLoginTokenDetails (
				IdAppUser
				,Token
				,AuthenticationToken
				,LoginEmail
				,LoginLink
				,IdAccountgroup
				)
			SELECT IdAppUser
				,@Token
				,AuthenticationToken
				,Email
				,'http://' + @WebsiteUrl + '/login_with_email/' + @Token + '/AgentWebsitePage%3Faction%3Dwelcome'
				,@IdAccountgroup
			FROM Appuser
			WHERE IdAppUser = @IdAppuser

			UPDATE BrokerWebsite_AgentWebsiteCreatedLog
			SET ProcessStatus = 1
			WHERE IdAgent = @IdAgent
				AND IdWebsite = @IdWebsite
				AND ProcessStatus = 0

			SELECT @IdAppuserContext = IdAppuserContext
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppuser

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 84
				,@Comments = 'Congratulations: Your New Agent Website is Launched'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = '{}'

			INSERT INTO AgentWebsite_Launch_Log
			SELECT @IdAppuser
				,GETDATE()

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsite_HomePageTemplates
					WHERE IdAppUser = @IdAppuser
						AND IsCurrentTemplate = 1
					)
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

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM AgentWebsite_CustomPage
					WHERE IdAppUser = @IdAppUser
					)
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
		ELSE
		BEGIN
			UPDATE BrokerWebsite_AgentWebsiteCreatedLog
			SET ProcessStatus = 1
				,STATUS = 1
			WHERE IdAgent = @IdAgent
				AND IdWebsite = @IdWebsite
				AND STATUS = 0

			SELECT @IdAccountgroup = IdAccountgroup
			FROM Cache_ParentAccounts
			WHERE IdWebsite = @IdWebsite

			SELECT @IdAppuserContext = IdAppuserContext
				,@IdAppuser = IdAppUser
			FROM AppUser_Contexts
			WHERE IdAgent = @IdAgent
				AND IdAccountgroup = @IdAccountgroup

			INSERT INTO AgentWebsite_Launch_Log
			SELECT @IdAppuser
				,GETDATE()

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 84
				,@Comments = 'Congratulations: Your New Agent Website is Launched'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = '{}'
		END
	END
	ELSE
	BEGIN
		EXEC [usp_CRM_BrokerWebsite_CreateAgentAccount] @Email = @Email
			,@FirstName = @FirstName
			,@LastName = @LastName
			,@IdAgent = @IdAgent
			,@IdWebsite = @IdWebsite

		SELECT @IdAppuser = IdAppuser
		FROM vw_AppUser_AppUserContexts
		WHERE IdAccountGroup = @IdWebsite
			AND IdAgent = @IdAgent

		INSERT INTO AgentWebsite_Launch_Log
		SELECT @IdAppuser
			,GETDATE()
			--INSERT INTO BrokerWebsite_AgentWebsiteCreatedLog (
			--	IdWebsite
			--	,IdAgent
			--	,IsTeam
			--	)
			--SELECT @IdWebsite
			--	,@IdAgent
			--	,@IsTeam
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_AgentWebsiteActivation
	TO [crm]
