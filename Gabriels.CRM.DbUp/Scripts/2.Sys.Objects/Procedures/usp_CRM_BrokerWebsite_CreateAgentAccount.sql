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

		INSERT INTO BrokerWebsite_AgentTemporaryLoginToken (
			IdAppuser
			,Token
			,HasLoggedIn
			,LoginEmail
			,IdAccountGroup
			,DateCreated
			)
		SELECT @IdAppUser
			,@Token
			,0
			,@Email
			,@IdAccountGroup
			,GETDATE()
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

		INSERT INTO BrokerWebsite_AgentTemporaryLoginToken (
			IdAppuser
			,Token
			,HasLoggedIn
			,LoginEmail
			,IdAccountGroup
			,DateCreated
			)
		SELECT @IdAppUser
			,@Token
			,0
			,@Email
			,@IdAccountGroup
			,GETDATE()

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
	END

	SELECT IdAppuser
		,Token
	FROM BrokerWebsite_AgentTemporaryLoginToken
	WHERE Token = @Token
		AND HasLoggedIn = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_CreateAgentAccount
	TO [crm]