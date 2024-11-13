SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_CreateUserforAgentWebsitePurchasedAgent]
AS
BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@IdAppuser INT
		,@Email VARCHAR(200)
		,@IdAgent VARCHAR(100)
		,@IdRole INT
		,@IdWebsite INT
		,@Token VARCHAR(500)
		,@IdAccountgroup INT
		,@WebsiteUrl VARCHAR(500)
		,@IdAppuserContext INT

	SELECT @IdRole = IdRole
	FROM Roles
	WHERE IdWebsite = 0
		AND RoleName = 'AgentWebsiteSubscriptionAgent'

	DECLARE @AgentLists TABLE (
		Id INT Identity(1, 1)
		,IdWebsite INT
		,IdAgent VARCHAR(500)
		,Firstname VARCHAR(500)
		,Lastname VARCHAR(500)
		,Email VARCHAR(500)
		,IdAccountgroup INT
		,IdAccount INT
		,AccountHierarchy VARCHAR(200)
		,FacebookUrl VARCHAR(500)
		,TwitterUrl VARCHAR(500)
		,LinkedInUrl VARCHAR(500)
		,InstagramUrl VARCHAR(500)
		,YoutubeUrl VARCHAR(500)
		,PinterestUrl VARCHAR(500)
		,PrimaryPhone VARCHAR(500)
		,SecondaryPhone VARCHAR(500)
		)

	INSERT INTO @AgentLists (
		IdWebsite
		,IdAgent
		,Firstname
		,Lastname
		,Email
		,IdAccountgroup
		,IdAccount
		,AccountHierarchy
		,FacebookUrl
		,TwitterUrl
		,LinkedInUrl
		,InstagramUrl
		,YoutubeUrl
		,PinterestUrl
		,PrimaryPhone
		,SecondaryPhone
		)
	SELECT B.IdWebsite
		,B.IdAgent
		,B.AgentNameFirst
		,B.AgentNameLast
		,B.AgentEmail
		,B.IdAccountGroup
		,B.IdAccount
		,B.AccountHierarchy
		,C.FacebookUrl
		,C.TwitterUrl
		,C.LinkedInUrl
		,C.InstagramUrl
		,C.YoutubeUrl
		,C.PinterestUrl
		,B.AgentPhonePrimary
		,B.AgentPhoneMobile
	FROM BrokerWebsite_AgentWebsiteCreatedLog A WITH (NOLOCK)
	INNER JOIN Cache_Agent B WITH (NOLOCK) ON A.IdWebsite = B.IdWebsite
		AND A.IdAgent = B.IdAgent
	LEFT JOIN Cache_Agent_ContactInfo C ON B.IdWebsite = C.IdWebsite
		AND B.IdAgent = C.IdAgent
	WHERE A.ProcessStatus = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @AgentLists
			)
	BEGIN
		SET @MinId = 1
		SET @MaxId = (
				SELECT MAX(Id)
				FROM @AgentLists
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @Email = (
					SELECT Email
					FROM @AgentLists
					WHERE Id = @MinId
					)
			SET @IdAgent = (
					SELECT IdAgent
					FROM @AgentLists
					WHERE Id = @MinId
					)
			SET @IdWebsite = (
					SELECT IdWebsite
					FROM @AgentLists
					WHERE Id = @MinId
					)
			SET @IdAccountgroup = (
					SELECT IdAccountgroup
					FROM @AgentLists
					WHERE Id = @MinId
					)
			SET @WebsiteUrl = (
					SELECT TOP 1 WebsiteUrl
					FROM Configuration_AccountGroupCRMUrlAssociation WITH (NOLOCK)
					WHERE IdAccountGroup = @IdAccountGroup
					)

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM Appuser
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
				SELECT Email
					,Firstname
					,Lastname
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'Velocity@123'), 2))
					,GETDATE()
					,NEWID()
					,'Y'
					,'Y'
					,1
					,GETDATE()
					,FacebookUrl
					,TwitterUrl
					,LinkedInUrl
					,InstagramUrl
					,YoutubeUrl
					,PinterestUrl
					,PrimaryPhone
					,SecondaryPhone
					,'https://' + REPLACE(LOWER(Firstname + Lastname), ' ', '') + '.' + @WebsiteUrl
					,GETDATE()
				FROM @AgentLists
				WHERE Id = @MinId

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
				SELECT @IdAppuser
					,IdAccountgroup
					,IdAccount
					,IdAgent
					,'AgentWebsiteSubscriptionAgent'
					,AccountHierarchy
					,2
					,1
					,1
				FROM @AgentLists
				WHERE Id = @MinId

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
			END

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_CreateUserforAgentWebsitePurchasedAgent
	TO [crm]