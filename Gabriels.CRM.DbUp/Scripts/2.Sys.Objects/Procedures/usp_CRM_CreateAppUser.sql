SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateAppUser] @Email VARCHAR(500)
	,@FirstName VARCHAR(100)
	,@LastName VARCHAR(100)
	,@Password VARCHAR(500)
	,--Encrypted MD5	
	@IdRecord VARCHAR(50)
	,@IdAccount INT
	,@IdAccountGroup INT
	,@LeadRoutingEnabled CHAR(1) = 'Y'
	,@IdNotificationPreference INT = NULL
	,@InstagramUrl VARCHAR(500) = NULL
	,@PrimaryEmail VARCHAR(500) = NULL
	,@PrimaryPhone VARCHAR(500) = NULL
	,@WebsiteName VARCHAR(500) = NULL
	,@FacebookUrl VARCHAR(500) = NULL
	,@TwitterUrl VARCHAR(500) = NULL
	,@LinkedInUrl VARCHAR(500) = NULL
	,@RealtorProfileUrl VARCHAR(500) = NULL
	,@IdWebsite INT = NULL	
AS
BEGIN
	DECLARE @AuthenticationToken VARCHAR(500)
		,@IdAppUser INT
		,@IdAppUserContext INT
		,@AgentWebsiteURL VARCHAR(500)
		,@GTSAgentID VARCHAR(100)
		,@AccountHierarchy NVARCHAR(200)
		,@WebsiteAccountHierarchy NVARCHAR(200)
		,@RecordType INT
		,@AuthorizeLoginAs BIT = 1
		,@PrimaryPhoneType INT = NULL
		,@CorpIdWebsite INT
		
	SELECT @IdWebsite = ClientIdWebSite
		,@CorpIdWebsite = IdWebsite
		,@AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT @WebsiteAccountHierarchy = AccountHierarchy
	FROM Cache_Websites_AccountHierarchy
	WHERE IdWebsite = @IdWebsite

	SELECT @GTSAgentID = GTSAgentId
	FROM Cache_Agent
	WHERE IdWebsite = @IdWebsite
		AND IdAgent = @IdRecord

	SELECT @AuthorizeLoginAs = CASE 
			WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue(CF.[Configuration], 'enableAgentAuthorizedLogInAs') = 'true'
				THEN 0
			END
	FROM Configuration_Feature CF WITH (NOLOCK)
	LEFT JOIN Configuration_WebsitePrimaryAccount CW WITH (NOLOCK) ON CW.IdWebsite = @IdWebsite
	WHERE CF.IdAccountGroup = @IdAccountGroup
		AND (
			CF.IdAccount = CW.IdAccountPrimary
			OR (
				CF.IdAccount = 0
				AND CW.IdWebsite IS NULL
				)
			)

	SELECT @PrimaryPhone = CASE 
			WHEN @IdWebsite = 561
				THEN AgentPhoneMobile
			ELSE @PrimaryPhone
			END
	FROM Cache_Agent
	WHERE IdWebsite = 561
		AND IdAgent = @IdRecord
		
	IF ISNULL(@PrimaryPhone, '') <> ''
	BEGIN
		SELECT @PrimaryPhoneType = IdPhoneType
		FROM Configuration_PhoneTypes
		WHERE [Name] = 'Mobile'
	END

	SELECT @WebsiteName = CASE 
			WHEN @IdWebsite = 561
				THEN LOWER(LTRIM(RTRIM(@FirstName)) + LTRIM(RTRIM(@LastName)) + '.goldengatesir.com/eng')
			ELSE @WebsiteName
			END

	IF (@IdWebsite = 561)
	BEGIN
		SET @Email = SUBSTRING(@Email, 1, CHARINDEX('@', @Email) - 1) + '@sothebysrealty.com'
	END

	SELECT @InstagramUrl = ISNULL(@InstagramUrl, InstagramUrl)
		,@FacebookUrl = ISNULL(@FacebookUrl, FacebookUrl)
		,@TwitterUrl = ISNULL(@TwitterUrl, TwitterUrl)
		,@LinkedInUrl = ISNULL(@LinkedInUrl, LinkedInUrl)
		,@IdNotificationPreference = ISNULL(DefaultNotificationPreference, 1)
	FROM Configuration_Website_Settings
	WHERE IdWebsite = @IdWebsite

	IF (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM dbo.vw_AppUser_AppUserContexts a
				INNER JOIN Cache_ParentAccounts cp
				ON a.IdAccountGroup = cp.IdAccountGroup AND a.IdAccount = cp.IdAccount
				WHERE cp.IdWebsite = @CorpIdWebsite
					AND DefaultContext = 1
					AND (IdAgent = @IdRecord OR Email = @Email)
				)
			)
	BEGIN
		INSERT INTO [dbo].[AppUser] (
			[Email]
			,[FirstName]
			,[LastName]
			,[Password]
			,[DateCreated]
			,[AuthenticationToken]
			,[LeadRoutingEnabled]
			,[IdNotificationPreference]
			,[InstagramUrl]
			,[ContactEmail]
			,[PrimaryPhone]
			,[ContactWebsite]
			,[FacebookUrl]
			,[TwitterUrl]
			,[LinkedInUrl]
			,[RealtorProfileUrl]
			,[AuthorizeLoginAs]
			,[PrimaryPhoneType]
			)
		SELECT [Email] = @Email
			,[FirstName] = @FirstName
			,[LastName] = ISNULL(@LastName, '')
			,[Password] = @Password
			,[DateCreated] = GETDATE()
			,[AuthenticationToken] = NEWID()
			,[LeadRoutingEnabled] = @LeadRoutingEnabled
			,[IdNotificationPreference] = @IdNotificationPreference
			,[InstagramUrl] = @InstagramUrl
			,[ContactEmail] = @PrimaryEmail
			,[PrimaryPhone] = @PrimaryPhone
			,[ContactWebsite] = @WebsiteName
			,[FacebookUrl] = @FacebookUrl
			,[TwitterUrl] = @TwitterUrl
			,[LinkedInUrl] = @LinkedInUrl
			,[RealtorProfileUrl] = @RealtorProfileUrl
			,[AuthorizeLoginAs] = @AuthorizeLoginAs
			,[PrimaryPhoneType] = @PrimaryPhoneType
			
			SET @IdAppUser = SCOPE_IDENTITY()
	END

	SELECT @AuthenticationToken = AuthenticationToken
	FROM Appuser 
	WHERE IdAppuser = @IdAppUser

	DECLARE @IdRole INT = NULL
		,@RoleName VARCHAR(100) = NULL

	SELECT @IdRole = UserDefaultRole
	FROM Configuration_Website_Settings
	WHERE IdWebsite = @IdWebsite

	IF @IdRole IS NULL
	BEGIN
		SELECT @IdRole = UserDefaultRole
		FROM Configuration_Website_Settings
		WHERE IdWebsite = 0
	END

	IF @IdAccountGroup = 170
		AND @IdWebsite = 170
	BEGIN
		SELECT @IdRole = IdRole
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Agent - Marketing'
	END

	SELECT @RoleName = RoleName
	FROM Roles
	WHERE IdRole = @IdRole

	INSERT INTO AppUser_Contexts (
		IdappUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,NAME
		,IsDefault
		,[RecordType]
		,[AccountHierarchy]
		)
	SELECT @IdAppUser
		,@IdAccountGroup
		,@IdAccount
		,@IdRecord
		,@RoleName
		,1
		,2
		,@AccountHierarchy

	SELECT @IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppuser = @IdAppuser
		AND IsDefault = 1

	SELECT @IdAppUser AS IdAppUser
		,@IdAppUserContext AS IdAppUserContext

	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppUserContext
		,@IdRole

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_UINotification
			WHERE IdWebsite = @CorpIdWebsite
			)
	BEGIN
		DECLARE @IdUINotificationType IntTVP

		INSERT INTO @IdUINotificationType
		SELECT IdUINotificationType
		FROM Configuration_UINotification
		WHERE IdWebsite = @CorpIdWebsite
			AND IsDefaultNotification = 1

		EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
			,@IdUINotificationType = @IdUINotificationType
	END

	INSERT INTO UserActivateDeactivateLogs (
		IdAppuser
		,Active
		,LoggedDate
		)
	SELECT @IdAppuser
		,'Y'
		,GETDATE()

	EXEC dbo.usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken = @AuthenticationToken -- varchar(500)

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
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CreateAppUser
	TO [crm]
