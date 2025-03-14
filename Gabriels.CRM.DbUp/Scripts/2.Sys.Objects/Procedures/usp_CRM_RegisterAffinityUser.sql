SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_RegisterAffinityUser] @Email VARCHAR(100)
	,@UserType VARCHAR(100) = NULL
	,@WorkingWith VARCHAR(100) = NULL
	,@Company VARCHAR(200)
	,@Name VARCHAR(200)
	,@Phone VARCHAR(30)
	,@Password NVARCHAR(255)
	,@IdWebsite INT
AS
BEGIN
	DECLARE @IdAccountgroup INT
		,@IdAccount INT
		,@IdAgent NVARCHAR(300)
		,@AccountHierarchy NVARCHAR(300)
		,@IdRole INT
		,@RoleName NVARCHAR(300)
		,@IdAppUser INT
		,@IdAppUserContext INT
		,@UserCreated BIT = 0
		,@AgentNameFirst NVARCHAR(300)
		,@AgentNameLast NVARCHAR(300)
		,@VelocityURL VARCHAR(500)

	INSERT INTO RegisterTrace_Test (
		UserType
		,WorkingWith
		,Company
		,[Name]
		,Phone
		,[Password]
		,IdWebsite
		)
	SELECT @UserType
		,@WorkingWith
		,@Company
		,@Name
		,@Phone
		,@Password
		,@IdWebsite

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser
			WHERE Email = @Email
			)
	BEGIN
		SELECT 0 AS 'Result'
	END
	ELSE
	BEGIN
		IF (
				@UserType = 'Brokerage'
				AND @IdWebsite <> 0
				)
		BEGIN
			EXEC [usp_CRM_BrokerWebsite_SaveAccountDetails] @IdWebsite = @IdWebsite
				,@Name = @Name

			SELECT @IdAccountgroup = IdAccountgroup
				,@IdAccount = IdAccount
				,@AccountHierarchy = AccountHierarchy
			FROM Cache_ParentAccounts
			WHERE IdWebsite = @IdWebsite

			SET @IdAgent = CAST(@IdWebsite AS VARCHAR) + '-aux-' + CAST(@IdWebsite AS VARCHAR)

			INSERT INTO Auxiliary_Agent (
				AdminGroup
				,IdAccount
				,IdAccountGroup
				,IdWebsite
				,IdAgent
				,AgentNameFirst
				,AgentNameLast
				,AgentEmail
				,AgentPhonePrimary
				,Active
				)
			SELECT 'Brokers'
				,@IdAccount
				,@IdAccountgroup
				,@IdWebsite
				,@IdAgent
				,@Name
				,''
				,@Email
				,@Phone
				,'Y'

			INSERT INTO Cache_Agent (
				AdminGroup
				,IdAccount
				,IdAccountGroup
				,IdWebsite
				,IdAgent
				,AgentNameFirst
				,AgentNameLast
				,AgentEmail
				,AgentPhonePrimary
				,AccountHierarchy
				)
			SELECT 'Brokers'
				,@IdAccount
				,@IdAccountgroup
				,@IdWebsite
				,@IdAgent
				,@Name
				,''
				,@Email
				,@Phone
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
				,AgentPhonePrimary
				,AccountHierarchy
				)
			SELECT 'Brokers'
				,@IdAccount
				,@IdAccountgroup
				,@IdWebsite
				,@IdAgent
				,@Name
				,''
				,@Email
				,@Phone
				,@AccountHierarchy

			SELECT @IdRole = IdRole
				,@RoleName = RoleName
			FROM Roles
			WHERE IdWebsite = 0
				AND RoleName = 'BW Free Subscription'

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
				)
			SELECT [Email] = @Email
				,[FirstName] = @Name
				,[LastName] = ''
				,[Password] = @Password ---CONVERT(VARCHAR(32), HashBytes('MD5', 'velocity@123'), 2)
				,[DateCreated] = GETDATE()
				,[AuthenticationToken] = NEWID()
				,[IdNotificationPreference] = 3
				,[ContactEmail] = @Email
				,[AuthorizeLoginAs] = 1
				,[Active] = 'Y'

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
				,3
				,@AccountHierarchy
				,1

			SET @IdAppUserContext = SCOPE_IDENTITY()

			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT @IdAppUserContext
				,@IdRole

			SET @UserCreated = 1

			DECLARE @Token VARCHAR(500)
				,@WebsiteUrl VARCHAR(500)
				,@NotificationData VARCHAR(MAX)
				,@LoginLink VARCHAR(500)
			DECLARE @NotifyData AS TABLE (
				RegistrantName VARCHAR(500)
				,LoginNow VARCHAR(500)
				)

			SET @Token = NEWID()

			SELECT @WebsiteUrl = WebsiteUrl
			FROM Configuration_AccountGroupCRMUrlAssociation
			WHERE IdAccountGroup = @IdAccountgroup
				AND IdAccount = 1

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
				,'http://' + @WebsiteUrl + '/login_with_email/' + @Token + '/DashboardPage'
				,IdAccountGroup
			FROM vw_AppUser_AppUserContexts
			WHERE IdAppUser = @IdAppUser

			SELECT @LoginLink = LoginLink
			FROM AppUser_TemporaryLoginTokenDetails
			WHERE IdAppUser = @IdAppUser

			INSERT INTO @NotifyData (
				RegistrantName
				,LoginNow
				)
			SELECT @Name
				,@LoginLink

			SET @NotificationData = (
					SELECT RegistrantName
						,LoginNow
					FROM @NotifyData
					FOR JSON AUTO
					)
			SET @NotificationData = REPLACE(REPLACE(REPLACE(@NotificationData, '[', ''), ']', ''),'\','')

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 18
				,@Comments = 'Broker Website Registration'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = @NotificationData
		END
		ELSE IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_Agent
				WHERE AgentEmail = @Email
					AND IdAccountGroup = 680
				)
		BEGIN
			SELECT @AgentNameFirst = AgentNameFirst
				,@AgentNameLast = AgentNameLast
				,@IdAgent = IdAgent
				,@IdAccount = IdAccount
				,@AccountHierarchy = AccountHierarchy
			FROM Cache_Agent
			WHERE AgentEmail = @Email
				AND IdAccountGroup = 680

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
				)
			SELECT [Email] = @Email
				,[FirstName] = @AgentNameFirst
				,[LastName] = @AgentNameLast
				,[Password] = @Password --CONVERT(VARCHAR(32), HashBytes('MD5', 'velocity@123'), 2)
				,[DateCreated] = GETDATE()
				,[AuthenticationToken] = NEWID()
				,[IdNotificationPreference] = 3
				,[ContactEmail] = @Email
				,[AuthorizeLoginAs] = 1
				,[Active] = 'Y'

			SET @IdAppUser = SCOPE_IDENTITY()

			SELECT @IdRole = IdRole
				,@RoleName = RoleName
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName = 'FreeSubscriptionAgent'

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
				,680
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

			SET @UserCreated = 1
			SET @IdWebsite = 680

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 52
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END
		ELSE IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_Agent
				WHERE AgentEmail = @Email
					AND IdAccountGroup = 10
				)
		BEGIN
			SELECT @AgentNameFirst = AgentNameFirst
				,@AgentNameLast = AgentNameLast
				,@IdAgent = IdAgent
				,@IdAccount = IdAccount
				,@AccountHierarchy = AccountHierarchy
			FROM Cache_Agent
			WHERE AgentEmail = @Email
				AND IdAccountGroup = 10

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
				)
			SELECT [Email] = @Email
				,[FirstName] = @AgentNameFirst
				,[LastName] = @AgentNameLast
				,[Password] = @Password ----CONVERT(VARCHAR(32), HashBytes('MD5', 'velocity@123'), 2)
				,[DateCreated] = GETDATE()
				,[AuthenticationToken] = NEWID()
				,[IdNotificationPreference] = 3
				,[ContactEmail] = @Email
				,[AuthorizeLoginAs] = 1
				,[Active] = 'Y'

			SET @IdAppUser = SCOPE_IDENTITY()

			SELECT @IdRole = IdRole
				,@RoleName = RoleName
			FROM Roles
			WHERE IdWebsite = 180
				AND RoleName = 'FreeSubscriptionAgent'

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
				,10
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

			SET @UserCreated = 1
			SET @IdWebsite = 180

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 52
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END
		ELSE
		BEGIN
			DECLARE @AgentCount INT

			SELECT @AgentCount = Count(*)
			FROM Auxiliary_Agent
			WHERE IdWebsite = 680

			SET @IdAgent = '680-aux-' + CONVERT(VARCHAR, @AgentCount)

			INSERT INTO Auxiliary_Agent (
				AdminGroup
				,IdAccount
				,IdAccountGroup
				,IdWebsite
				,IdAgent
				,AgentNameFirst
				,AgentNameLast
				,AgentEmail
				,AgentPhonePrimary
				,Active
				)
			SELECT 'Brokers'
				,1
				,680
				,680
				,@IdAgent
				,@Name
				,''
				,@Email
				,''
				,'Y'

			SET @AccountHierarchy = (
					SELECT TOP 1 AccountHierarchy
					FROM Cache_ParentAccounts
					WHERE IdAccountGroup = 680
						AND IdAccount = 1
					)

			INSERT INTO Cache_Agent (
				AdminGroup
				,IdAccount
				,IdAccountGroup
				,IdWebsite
				,IdAgent
				,AgentNameFirst
				,AgentNameLast
				,AgentEmail
				,AgentPhonePrimary
				,AccountHierarchy
				)
			SELECT 'Brokers'
				,1
				,680
				,680
				,@IdAgent
				,@Name
				,''
				,@Email
				,''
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
				,AgentPhonePrimary
				,AccountHierarchy
				)
			SELECT 'Brokers'
				,1
				,680
				,680
				,@IdAgent
				,@Name
				,''
				,@Email
				,''
				,@AccountHierarchy

			SELECT @IdRole = IdRole
				,@RoleName = RoleName
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName = 'FreeSubscriptionAgent'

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
				)
			SELECT [Email] = @Email
				,[FirstName] = @Name
				,[LastName] = ''
				,[Password] = @Password ---CONVERT(VARCHAR(32), HashBytes('MD5', 'velocity@123'), 2)
				,[DateCreated] = GETDATE()
				,[AuthenticationToken] = NEWID()
				,[IdNotificationPreference] = 3
				,[ContactEmail] = @Email
				,[AuthorizeLoginAs] = 1
				,[Active] = 'Y'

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
				,680
				,1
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

			SET @UserCreated = 1
			SET @IdWebsite = 680

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 52
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END

		DECLARE @IdUINotificationType IntTVP

		INSERT INTO @IdUINotificationType
		SELECT IdUINotificationType
		FROM Configuration_UINotification
		WHERE IdWebsite = @IdWebsite
			AND IsRegistrationNotification = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM @IdUINotificationType
				)
		BEGIN
			EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
				,@IdUINotificationType = @IdUINotificationType
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM AppUserLoginTokenForAffinity
				WHERE IdAppUser = @IdAppUser
				)
			UPDATE AppUserLoginTokenForAffinity
			SET LoginToken = NEWID()
			WHERE IdAppUser = @IdAppUser
		ELSE
			INSERT INTO AppUserLoginTokenForAffinity (
				IdAppUser
				,LoginToken
				,UnsubscribeToken
				)
			SELECT @IdAppUser
				,NEWID()
				,NEWID()

		SELECT @IdAccountGroup = b.IdAccountGroup
			,@IdAccount = b.IdAccountPrimary
		FROM AppUser_Contexts a
		INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		WHERE a.IdAppUser = @IdAppUser

		SELECT @VelocityURL = WebsiteUrl
		FROM Configuration_AccountGroupCRMUrlAssociation
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		IF ISNULL(@VelocityURL, '') = ''
			SELECT @VelocityURL = WebsiteUrl
			FROM Configuration_AccountGroupCRMUrlAssociation
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = 0

		IF @UserCreated = 1
			SELECT @IdAppUser AS IdAppUser
				,'http://' + @VelocityURL + '/impersonate.aspx?token=' + (
					SELECT LoginToken
					FROM AppUserLoginTokenForAffinity
					WHERE IdAppUser = @IdAppUser
					) AS LoginToken
		ELSE
			SELECT - 1 AS IdAppUser
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_TrialPeriod
			WHERE IdAppUser = @IdAppUser
			)
		AND @UserType = 'Brokerage'
	BEGIN
		INSERT INTO BrokerWebsite_TrialPeriod (
			IdAppUser
			,IdWebsite
			,TrialStartDate
			,TrialEndDate
			,IsPaymentCompleted
			,DateCreated
			)
		SELECT @IdAppUser
			,@IdWebsite
			,GETDATE()
			,DATEADD(DD, 14, GETDATE())
			,0
			,GETDATE()
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RegisterAffinityUser
	TO [crm]