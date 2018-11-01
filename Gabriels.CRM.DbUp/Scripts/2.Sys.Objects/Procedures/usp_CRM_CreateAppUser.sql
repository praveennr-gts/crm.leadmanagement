SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateAppUser
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateAppUser] @Email VARCHAR(500)
	,@FirstName VARCHAR(100)
	,@LastName VARCHAR(100)
	,@Password VARCHAR(500)
	,--Encrypted MD5	
	@IdRecord VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@LeadRoutingEnabled CHAR(1) = 'Y'
	,@IdNotificationPreference INT = 1
	,--By Default, Email Only
	@InstagramUrl VARCHAR(500) = NULL
	,@ContactEmail VARCHAR(500) = NULL
	,@ContactMobile VARCHAR(500) = NULL
	,@ContactWebsite VARCHAR(500) = NULL
	,@FacebookUrl VARCHAR(500) = NULL
	,@TwitterUrl VARCHAR(500) = NULL
	,@LinkedInUrl VARCHAR(500) = NULL
	,@RealtorProfileUrl VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @AuthenticationToken VARCHAR(500)
	DECLARE @IdAppUser INT
	DECLARE @IdWebsite INT
	DECLARE @AgentWebsiteURL VARCHAR(500)
	DECLARE @ContactMobile1 VARCHAR(100)
	DECLARE @ContactWebsite1 VARCHAR(100)
	DECLARE @GTSAgentID VARCHAR(100)

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @GTSAgentID = GTSAgentId
	FROM Cache_Agent
	WHERE IdWebsite = @IdWebsite
		AND IdAgent = @IdRecord

	SELECT @ContactMobile1 = ISNULL(AgentPhoneMobile, '')
	FROM Cache_Agent
	WHERE IdWebsite = 561
		AND IdAgent = @IdRecord

	SELECT @ContactWebsite1 = LOWER(LTRIM(RTRIM(@FirstName)) + LTRIM(RTRIM(@LastName)) + '.goldengatesir.com/eng')

	IF (
			NOT EXISTS (
				SELECT *
				FROM dbo.AppUser
				WHERE IdRecord = @IdRecord
					AND IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
				)
			)
	BEGIN
		INSERT INTO [dbo].[AppUser] (
			[Email]
			,[FirstName]
			,[LastName]
			,[Password]
			,[IdAccount]
			,[IdAccountGroup]
			,[IdRecord]
			,[RecordType]
			,[DateCreated]
			,[AuthenticationToken]
			,[LeadRoutingEnabled]
			,[IdNotificationPreference]
			,[InstagramUrl]
			,[ContactEmail]
			,[ContactMobile]
			,[ContactWebsite]
			,[FacebookUrl]
			,[TwitterUrl]
			,[LinkedInUrl]
			,[RealtorProfileUrl]
			,[GTSAgentId]
			)
		SELECT [Email] = @Email
			,[FirstName] = @FirstName
			,[LastName] = ISNULL(@LastName, '')
			,[Password] = @Password
			,[IdAccount] = @IdAccount
			,[IdAccountGroup] = @IdAccountGroup
			,[IdRecord] = LOWER(@IdRecord)
			,[RecordType] = 2
			,-- ONLY AGENT will be created.
			[DateCreated] = GETDATE()
			,[AuthenticationToken] = NEWID()
			,[LeadRoutingEnabled] = @LeadRoutingEnabled
			,[IdNotificationPreference] = CASE 
				WHEN (@IdWebsite = 279)
					THEN 3
				ELSE @IdNotificationPreference
				END
			,[InstagramUrl] = CASE 
				WHEN @IdWebsite = 514
					THEN 'https://www.instagram.com/bhhsnj/'
				WHEN @IdWebsite = 452
					THEN 'https://www.instagram.com/KuperSIR/'
				WHEN @IdWebsite IN (
						288
						,395
						,398
						,561
						)
					THEN 'https://www.instagram.com/goldengatesir'
				ELSE ''
				END
			,[ContactEmail] = ISNULL(@ContactEmail, '')
			,[ContactMobile] = CASE 
				WHEN @IdWebsite = 561
					THEN @ContactMobile1
				ELSE ISNULL(@ContactMobile, '')
				END
			,[ContactWebsite] = CASE 
				WHEN @IdWebsite = 561
					THEN @ContactWebsite1
				ELSE ISNULL(@ContactWebsite, '')
				END
			,[FacebookUrl] = CASE 
				WHEN @IdWebsite = 514
					THEN 'https://www.facebook.com/BHHSNJ/'
				WHEN @IdWebsite = 452
					THEN 'http://www.facebook.com/KuperSIR/'
				WHEN @IdWebsite IN (
						288
						,395
						,398
						,561
						)
					THEN 'https://www.facebook.com/goldengatesothebysrealty'
				ELSE ''
				END
			,[TwitterUrl] = CASE 
				WHEN @IdWebsite = 514
					THEN 'https://twitter.com/BHHSNJ'
				WHEN @IdWebsite = 452
					THEN 'http://www.twitter.com/KuperSIR/'
				WHEN @IdWebsite IN (
						288
						,395
						,398
						,561
						)
					THEN 'https://twitter.com/goldengatesir'
				ELSE ''
				END
			,[LinkedInUrl] = CASE 
				WHEN @IdWebsite = 514
					THEN 'https://www.linkedin.com/company/bhhsnj'
				WHEN @IdWebsite = 452
					THEN 'http://www.linkedin.com/company/kuper-sothebys-international-realty/'
				WHEN @IdWebsite IN (
						288
						,395
						,398
						,561
						)
					THEN 'https://www.linkedin.com/company/324415'
				ELSE ''
				END
			,[RealtorProfileUrl] = ISNULL(@RealtorProfileUrl, '')
			,[GTSAgentID] = @GTSAgentID
	END

	SELECT @IdAppUser = IdAppUser
		,@AuthenticationToken = AuthenticationToken
	FROM dbo.AppUser
	WHERE Email = @Email

	SELECT @IdAppUser AS IdAppUser

	DECLARE @IdRole INT = NULL

	SELECT @IdRole = IdRole
	FROM roles
	WHERE Rolename = 'Default Agent'
		AND IdWebsite = @IdWebsite

	IF @IdRole IS NULL
	BEGIN
		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'Default Agent'
			AND IdWebsite = 0
	END

	INSERT INTO AppUser_Contexts (
		IdappUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,NAME
		,IsDefault
		)
	SELECT @IdAppUser
		,@IdAccountGroup
		,@IdAccount
		,@IdRecord
		,'Default Agent'
		,1

	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT IdAppUserContext
		,@IdRole
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser

	EXEC dbo.usp_Utility_GetAgentByAuthenticationToken @AuthenticationToken = @AuthenticationToken -- varchar(500)

	SELECT @AgentWebsiteURL = Agenturl
	FROM dbo.Cache_Agent
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdAgent = @IdRecord
		AND IdWebsite = 452

	IF (@IdWebsite = 452)
	BEGIN
		IF (
				NOT EXISTS (
					SELECT *
					FROM dbo.Configuration_AgentWebsites
					WHERE IdAgent = @IdRecord
						AND IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
					)
				)
		BEGIN
			INSERT INTO [dbo].[Configuration_AgentWebsites] (
				IdAccountGroup
				,IdAccount
				,IdAgent
				,AgentWebsiteUrl
				,agentprofilevideo_evoker
				)
			SELECT IdAccountGroup = @IdAccountGroup
				,IdAccount = @IdAccount
				,IdAgent = @IdRecord
				,AgentWebsiteUrl = CASE 
					WHEN (
							@AgentWebsiteURL NOT LIKE 'http://_%.kuperrealty.com'
							AND ISNULL(@AgentWebsiteURL, '') <> ''
							)
						THEN 'http://' + @AgentWebsiteURL + '.kuperrealty.com'
					ELSE @AgentWebsiteURL
					END
				,agentprofilevideo_evoker = ''
		END
	END
			--SELECT SCOPE_IDENTITY() AS IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateAppUser
	TO [crm]