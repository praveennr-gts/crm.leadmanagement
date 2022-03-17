SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO
---EXEC [usp_CRM_RegisterCityHomesUser] @Name='city DB',@Email='citydb@gmail.com',@Password='test',@Phone='1234567890',@PrimaryServiceArea='county'
CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RegisterCityHomesUser] @Name VARCHAR(100)
	,@Email VARCHAR(100)
	,@Password VARCHAR(500)
	,@Phone VARCHAR(30) = NULL
	,@PrimaryServiceArea VARCHAR(100) = NULL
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
		,@IdAgent VARCHAR(30)
		,@IdAccountGroup INT = 680
		,@IdAccount INT = 1

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM AppUser
			WHERE Email = @Email
			)
	BEGIN
		SET @Name = LTRIM(RTRIM(@Name))
		SET @FirstName = LEFT(@Name, LEN(@Name) - CHARINDEX(' ', REVERSE(@Name)))
		SET @LastName = SUBSTRING(@Name, LEN(@Name) - CHARINDEX(' ', REVERSE(@Name)) + 2, LEN(@Name))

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

		INSERT INTO AppUser_PrimaryServiceArea (
			IdAppUser
			,PrimaryServiceArea
			)
		SELECT @IdAppUser
			,@PrimaryServiceArea

		DECLARE @IdUINotificationType IntTVP

		INSERT INTO @IdUINotificationType
		SELECT IdUINotificationType
		FROM Configuration_UINotification
		WHERE IdWebsite = 680
			AND IsRegistrationNotification = 1

		EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
			,@IdUINotificationType = @IdUINotificationType
			
		DECLARE @IdNotificationType INT
		,@UpdateAgentProfileIdNotificationType INT
			
		SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

        SELECT  @UpdateAgentProfileIdNotificationType = IdNotificationType
		    FROM NotificationType  
			WHERE [Description] = 'AgentProfileUpdated'

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
			,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = 'the Free Account'	

		EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @UpdateAgentProfileIdNotificationType
			,@Comments = 'Update Agent Profile'
			,@IdAppUserContext = @IdAppUserContext
			,@NotificationData = 'The Free Account'	       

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
	ON [dbo].[usp_CRM_RegisterCityHomesUser]
	TO [crm]