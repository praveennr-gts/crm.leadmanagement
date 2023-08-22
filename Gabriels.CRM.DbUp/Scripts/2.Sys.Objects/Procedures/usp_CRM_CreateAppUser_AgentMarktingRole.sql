SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateAppUser_AgentMarktingRole] @Email VARCHAR(500)
	,@IdWebsite INT
	,@Password VARCHAR(500)
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdRecord VARCHAR(50)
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
		,@FirstName VARCHAR(100)
		,@LastName VARCHAR(100)
		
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
		,@PrimaryPhoneType INT = NULL
		
	SELECT @FirstName = AgentNameFirst
		,@LastName = AgentNameLast
		,@PrimaryPhone = AgentPhonePrimary
	FROM Cache_Agent
	WHERE IdWebsite = @IdWebsite
		AND IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdAgent = @IdRecord
		AND AgentEmail = @Email
		
	IF ISNULL(@PrimaryPhone, '') <> ''
	BEGIN
		SELECT @PrimaryPhoneType = IdPhoneType
		FROM Configuration_PhoneTypes
		WHERE [Name] = 'Mobile'
	END

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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

	SELECT @InstagramUrl = ISNULL(@InstagramUrl, InstagramUrl)
		,@FacebookUrl = ISNULL(@FacebookUrl, FacebookUrl)
		,@TwitterUrl = ISNULL(@TwitterUrl, TwitterUrl)
		,@LinkedInUrl = ISNULL(@LinkedInUrl, LinkedInUrl)
		,@IdNotificationPreference = ISNULL(DefaultNotificationPreference, 1)
	FROM Configuration_Website_Settings
	WHERE IdWebsite = @IdWebsite

	IF EXISTS (
			SELECT 1
			FROM dbo.vw_AppUser_AppUserContexts
			WHERE IdAgent = @IdRecord
				AND IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND DefaultContext = 1
			)
	BEGIN
		SELECT *
		FROM vw_AppUser_AppUserContexts
		WHERE Email = @Email
	END

	IF (
			NOT EXISTS (
				SELECT 1
				FROM dbo.vw_AppUser_AppUserContexts
				WHERE IdAgent = @IdRecord
					AND IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND DefaultContext = 1
				)
			)
	BEGIN TRY
		BEGIN TRAN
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
			,[Active]
			,[PrimaryPhoneType]
			)
		SELECT [Email] = @Email
			,[FirstName] = @FirstName
			,[LastName] = ISNULL(@LastName, '')
			,[Password] = LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', @Password), 2))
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
			,[Active] = 'Y'
			,[PrimaryPhoneType] = @PrimaryPhoneType
			END

		SELECT @IdAppUser = IdAppUser
			,@AuthenticationToken = AuthenticationToken
		FROM dbo.AppUser
		WHERE Email = @Email

		DECLARE @IdRole INT = NULL
			,@RoleName VARCHAR(100) = NULL

		IF @IdAccountGroup = 170
			AND @IdWebsite = 170
			AND @IdAccount IN (
				83985
				,83946
				,83852
				,83851
				,83850
				,83808
				,82518
				,82517
				,82237
				,82236
				,82091
				,82090
				,78228
				,78205
				,78204
				,78203
				,78202
				,78230
				,83987
				,82163
				,78242,82525
				)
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

		INSERT INTO UserActivateDeactivateLogs (
			IdAppuser
			,Active
			,LoggedDate
			)
		SELECT @IdAppuser
			,'Y'
			,GETDATE()

		COMMIT TRAN

		SELECT 'Sucessfully Created' AS Result
			,FirstName
			,LastName
			,Email
			,IdAgent
			,IdAccountGroup
			,IdAccount
			,ContextName
			,Active
		FROM vw_AppUser_AppUserContexts
		WHERE IdAppUser = @IdAppUser
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

		SELECT ERROR_LINE() AS ErrorLine
			,ERROR_MESSAGE() AS ErrorMessage;
	END CATCH
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_CreateAppUser_AgentMarktingRole
	TO [crm]