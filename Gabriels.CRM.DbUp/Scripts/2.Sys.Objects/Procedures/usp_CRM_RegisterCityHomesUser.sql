SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RegisterCityHomesUser] @IdAgent VARCHAR(30) = NULL
	,@Name VARCHAR(100)
	,@Email VARCHAR(100)
	,@Password VARCHAR(500)
	,@Phone VARCHAR(30) = NULL
	,@IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
AS
BEGIN
	DECLARE @FirstName VARCHAR(100)
		,@LastName VARCHAR(100)
		,@IdAppUser INT
		,@IdAppUserContext INT
		,@AccountHierarchy NVARCHAR(200)
		,@AgentCount INT
		,@IdRole INT
		,@RoleName VARCHAR(100)

    SET @IdAgent = LOWER(@IdAgent)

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
				,@IdAccount
				,@IdAccountGroup
				,680
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,'Y'
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM Cache_Agent
				WHERE IdAgent = @IdAgent
					AND IdAccountGroup = 680
				)
		BEGIN
			SELECT @IdAccount = IdAccount
				,@IdAccountGroup = IdAccountGroup
				,@AccountHierarchy = AccountHierarchy
			FROM Cache_Agent
			WHERE IdAccountGroup = 680
				AND IdAgent = @IdAgent
		END
		ELSE
		BEGIN
			SET @AccountHierarchy = (
					SELECT TOP 1 AccountHierarchy
					FROM Cache_ParentAccounts
					WHERE IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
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
				,@IdAccount
				,@IdAccountGroup
				,680
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,@AccountHierarchy

			INSERT INTO Cache_Agent_RegisteredUsers (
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
				,@IdAccountGroup
				,680
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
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
				,@IdAccountGroup
				,680
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,@AccountHierarchy

			INSERT INTO Cache_Agent_ContactInfo_RegisteredUsers (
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
				,@IdAccountGroup
				,680
				,@IdAgent
				,@FirstName
				,@LastName
				,@Email
				,ISNULL(@Phone, '')
				,@AccountHierarchy
		END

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

		SELECT IdAppUser
			,Email
			,FirstName
			,LastName
			,AuthenticationToken
		FROM AppUser
		WHERE IdAppUser = @IdAppUser
	END
	ELSE
	BEGIN
		SELECT @IdAppUser = IdAppUser
		FROM AppUser
		WHERE Email = @Email

		SET @AccountHierarchy = (
				SELECT TOP 1 AccountHierarchy
				FROM Cache_ParentAccounts
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
				)
				
		UPDATE Cache_Agent
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE AgentEmail = @Email AND IdAccountGroup = @IdAccountGroup
		
		UPDATE Cache_Agent_ContactInfo
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE AgentEmail = @Email AND IdAccountGroup = @IdAccountGroup

		UPDATE AppUser_Contexts
		SET IdAccount = @IdAccount
			,AccountHierarchy = @AccountHierarchy
			,IdAgent = @IdAgent
		WHERE IdAppUser = @IdAppUser

		SELECT NULL AS IdAppUser
			,NULL AS Email
			,NULL AS FirstName
			,NULL AS LastName
			,NULL AS AuthenticationToken
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RegisterCityHomesUser
	TO [crm]