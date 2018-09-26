DECLARE @IdAppUser INT
	,@IdRole INT = NULL

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'ALEX.BROWN@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000013'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000013'
			,'Alex'
			,'Browon'
			,lower('ALEX.BROWN@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'ALEX.BROWN@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('ALEX.BROWN@elliman.com')
			,'Alex'
			,'Browon'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Alex'), 2))
			,526
			,537
			,'537-AUX0000013'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'ALEX.BROWN@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000013'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'Cindy.Algarin@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000014'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000014'
			,'Cindy'
			,'Algarin'
			,lower('Cindy.Algarin@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'Cindy.Algarin@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('Cindy.Algarin@elliman.com')
			,'Cindy'
			,'Algarin'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Cindy'), 2))
			,526
			,537
			,'537-AUX0000014'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'Cindy.Algarin@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000014'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'Dana.Lovell@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000015'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000015'
			,'Dana'
			,'Lovell'
			,lower('Dana.Lovell@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'Dana.Lovell@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('Dana.Lovell@elliman.com')
			,'Dana'
			,'Lovell'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Dana'), 2))
			,526
			,537
			,'537-AUX0000015'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'Dana.Lovell@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000015'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'Karen.Palacios@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000016'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000016'
			,'Karen'
			,'Palacios'
			,lower('Karen.Palacios@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'Karen.Palacios@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('Karen.Palacios@elliman.com')
			,'Karen'
			,'Palacios'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Karen'), 2))
			,526
			,537
			,'537-AUX0000016'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'Karen.Palacios@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000016'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'leah.goldenberg@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000017'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000017'
			,'Leah'
			,'Goldenberg'
			,lower('leah.goldenberg@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'leah.goldenberg@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('leah.goldenberg@elliman.com')
			,'Leah'
			,'Goldenberg'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Leah'), 2))
			,526
			,537
			,'537-AUX0000017'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'leah.goldenberg@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000017'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'Mark.Millan@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000018'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000018'
			,'Mark'
			,'Millan'
			,lower('Mark.Millan@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'Mark.Millan@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('Mark.Millan@elliman.com')
			,'Mark'
			,'Millan'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Mark'), 2))
			,526
			,537
			,'537-AUX0000018'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'Mark.Millan@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000018'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM Auxiliary_Agent WITH (NOLOCK)
		WHERE AgentEmail = 'Zach.Gutierrez@elliman.com'
		)
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Auxiliary_Agent WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND IdAgent = '537-AUX0000019'
			)
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUX0000019'
			,'Zach'
			,'Gutierrez'
			,lower('Zach.Gutierrez@elliman.com')
			,'Y'

	IF NOT EXISTS (
			SELECT 1
			FROM AppUser WITH (NOLOCK)
			WHERE IdAccountGroup = 526
				AND Email = 'Zach.Gutierrez@elliman.com'
			)
	BEGIN
		INSERT INTO AppUser (
			Email
			,FirstName
			,LastName
			,Password
			,IdAccountGroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			)
		SELECT lower('Zach.Gutierrez@elliman.com')
			,'Zach'
			,'Gutierrez'
			,lower(convert(VARCHAR(500), hashbytes('MD5', 'Zach'), 2))
			,526
			,537
			,'537-AUX0000019'
			,2
			,Getdate()
			,NEWID()
			,'Y'

		SELECT @IdAppUser = IdAppUser
		FROM dbo.AppUser
		WHERE Email = 'Zach.Gutierrez@elliman.com'

		SELECT @IdRole = IdRole
		FROM roles
		WHERE Rolename = 'City Realty Consultant'
			AND IdWebsite = 526

		INSERT INTO AppUser_Contexts (
			IdappUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,NAME
			,IsDefault
			)
		SELECT @IdAppUser
			,526
			,537
			,'537-AUX0000019'
			,'City Realty Consultant'
			,1

		IF ISNULl(@IdRole, '') <> ''
			INSERT INTO AppUser_Context_Roles (
				IdAppUserContext
				,IdRole
				)
			SELECT IdAppUserContext
				,@IdRole
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
	END
END

IF NOT EXISTS (
		SELECT 1
		FROM AppUser WITH (NOLOCK)
		WHERE IdAccountGroup = 526
			AND Email = 'Kevin.Thomas@elliman.com'
		)
BEGIN
	INSERT INTO AppUser (
		Email
		,FirstName
		,LastName
		,Password
		,IdAccountGroup
		,IdAccount
		,IdRecord
		,RecordType
		,DateCreated
		,AuthenticationToken
		,Active
		)
	SELECT lower('Kevin.Thomas@elliman.com')
		,'Kevin'
		,'Thomas'
		,lower(convert(VARCHAR(500), hashbytes('MD5', 'Kevin'), 2))
		,526
		,537
		,'537-admin'
		,2
		,Getdate()
		,NEWID()
		,'Y'

	SELECT @IdAppUser = IdAppUser
	FROM dbo.AppUser
	WHERE Email = 'Kevin.Thomas@elliman.com'

	SELECT @IdRole = IdRole
	FROM roles
	WHERE Rolename = 'City Realty Manager'
		AND IdWebsite = 526

	INSERT INTO AppUser_Contexts (
		IdappUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,NAME
		,IsDefault
		)
	SELECT @IdAppUser
		,526
		,537
		,'537-admin'
		,'City Realty Manager'
		,1

	IF ISNULl(@IdRole, '') <> ''
		INSERT INTO AppUser_Context_Roles (
			IdAppUserContext
			,IdRole
			)
		SELECT IdAppUserContext
			,@IdRole
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppUser
END