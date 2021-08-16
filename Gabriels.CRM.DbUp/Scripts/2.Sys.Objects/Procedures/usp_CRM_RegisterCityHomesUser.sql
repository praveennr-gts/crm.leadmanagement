SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RegisterCityHomesUser] @IdAgent VARCHAR(30) = NULL
	,@Name VARCHAR(100)
	,@Email VARCHAR(100)
	,@Password VARCHAR(500)
	,@Phone VARCHAR(30) = NULL
AS
BEGIN
	DECLARE @FirstName VARCHAR(100)
		,@LastName VARCHAR(100)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAppUser INT
		,@IdAppUserContext INT
		,@AccountHierarchy NVARCHAR(200)
		,@AgentCount INT
		,@IdRole INT
		,@RoleName VARCHAR(100)
		,@IdNotificationType INT

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE [Description] = 'Post Purchase Welcome Email - Free Account/Velocity CRM Notification'

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM AppUser
			WHERE Email = @Email
			)
	BEGIN
		SET @Name = LTRIM(RTRIM(@Name))
		SET @FirstName = LEFT(@Name, LEN(@Name) - CHARINDEX(' ', REVERSE(@Name)))
		SET @LastName = SUBSTRING(@Name, LEN(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, LEN(@Name))

		IF ISNULL(@IdAgent, '') = ''
		BEGIN
			SELECT @AgentCount = Count(*)
			FROM Auxiliary_Agent
			WHERE IdWebsite = 618

			SET @IdAgent = '618-aux-' + CONVERT(VARCHAR, @AgentCount)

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
				,618
				,618
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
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
				,1
				,618
				,618
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,'618/618/1'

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
				,618
				,618
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,'618/618/1'
		END

		SELECT @IdAccount = IdAccount
			,@IdAccountGroup = IdAccountGroup
			,@AccountHierarchy = AccountHierarchy
		FROM Cache_Agent
		WHERE IdWebsite = 618
			AND IdAgent = @IdAgent

		SELECT @IdRole = IdRole
			,@RoleName = RoleName
		FROM Roles
		WHERE IdWebsite = 618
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
			,[ContactMobile]
			,[AuthorizeLoginAs]
			,[Active]
			)
		SELECT [Email] = @Email
			,[FirstName] = @FirstName
			,[LastName] = ISNULL(@LastName, '')
			,[Password] = @Password
			,[DateCreated] = GETDATE()
			,[AuthenticationToken] = NEWID()
			,[IdNotificationPreference] = 3
			,[ContactEmail] = @Email
			,[ContactMobile] = ISNULL(@Phone, '')
			,[AuthorizeLoginAs] = 1
			,[Active] = 'N'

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
			)
		SELECT @IdAppUser
			,@IdAccountGroup
			,@IdAccount
			,@IdAgent
			,@RoleName
			,1
			,2
			,@AccountHierarchy

		SET @IdAppUserContext = SCOPE_IDENTITY()

		INSERT INTO AppUser_Context_Roles (
			IdAppUserContext
			,IdRole
			)
		SELECT @IdAppUserContext
			,@IdRole

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
			,@Comments = 'Post Purchase Welcome Email - Free Account/Velocity CRM Notification'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = 'the Free Account'

		SELECT IdAppUser
			,Email
			,FirstName
			,LastName
			,AuthenticationToken
		FROM AppUser
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
		SELECT NULL AS IdAppUser
			,NULL AS Email
			,NULL AS FirstName
			,NULL AS LastName
			,NULL AS AuthenticationToken
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RegisterCityHomesUser
	TO [crm]