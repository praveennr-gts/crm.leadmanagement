IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Master Admin'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Admin - General Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Admin - General Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Assistant Administrator'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Assistant Administrator'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Lead Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Lead Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Marketing Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Marketing Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Default Agent'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName LIKE '%Designer%'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'DE Designer'
		,526
END
GO

DECLARE @MasterAdminIdRole INT
	,@AdminGeneralManagerIdRole INT
	,@AssistantAdminIdRole INT
	,@LeadManagerIdRole INT
	,@MarketingManagerIdRole INT
	,@DefaultAgentIdRole INT
	,@DesignerIdRole INT
	,@MinId INT
	,@MaxId INT
	,@IdRole INT
	,@RoleName VARCHAR(100)
	,@Agentfirstname VARCHAR(100)
	,@AgentLastName VARCHAR(100)
	,@AgentEmail VARCHAR(100)
	,@IdAppuser INT
	,@MindId1 INT
	,@MaxId1 INT
	,@IdRecord VARCHAR(50)

SET @MasterAdminIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Master Admin'
		)
SET @AdminGeneralManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Admin - General Manager'
		)
SET @AssistantAdminIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Assistant Administrator'
		)
SET @LeadManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Lead Manager'
		)
SET @MarketingManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Marketing Manager'
		)
SET @DefaultAgentIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Default Agent'
		)
SET @DesignerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName LIKE '%Designer%'
		)

CREATE TABLE #IdRole (
	Id INT Identity
	,IdRole INT
	,RoleName VARCHAR(100)
	)

INSERT INTO #IdRole (
	IdRole
	,RoleName
	)
SELECT @MasterAdminIdRole
	,'Master Admin'

UNION ALL

SELECT @AdminGeneralManagerIdRole
	,'Admin - General Manager'

UNION ALL

SELECT @AssistantAdminIdRole
	,'Assistant Administrator'

UNION ALL

SELECT @LeadManagerIdRole
	,'Lead Manager'

UNION ALL

SELECT @MarketingManagerIdRole
	,'Marketing Manager'

UNION ALL

SELECT @DefaultAgentIdRole
	,'Default Agent'

UNION ALL

SELECT @DesignerIdRole
	,'DE Designer'

CREATE TABLE #UserDetails (
	Id INT Identity
	,Agentfirstname VARCHAR(100)
	,AgentLastname VARCHAR(100)
	,AgentEmail VARCHAR(100)
	,UserRole VARCHAR(100)
	)

SET @MinId = 1
SET @MaxId = (
		SELECT MAX(Id)
		FROM #IdRole
		)

WHILE (@MinId <= @MaxId)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM #IdRole
			WHERE Id = @MinId
			)
	SET @RoleName = (
			SELECT RoleName
			FROM #IdRole
			WHERE Id = @MinId
			)

	IF NOT EXISTS (
			SELECT 1
			FROM RolePermissions
			WHERE IdRole IN (
					SELECT IdRole
					FROM #IdRole
					WHERE Id = @MinId
					)
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,Idpermission
		FROM [permissions] a
		INNER JOIN DE_Role_Permissions b ON A.PermissionName = B.PermissionName
			AND A.[Key] = B.[Key]
		WHERE b.RoleName = @RoleName
	END
	ELSE
	BEGIN
		DELETE
		FROM RolePermissions
		WHERE IdRole = @IdRole

		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,Idpermission
		FROM [permissions] a
		INNER JOIN DE_Role_Permissions b ON A.PermissionName = B.PermissionName
			AND A.[Key] = B.[Key]
		WHERE b.RoleName = @RoleName
	END

	INSERT INTO #UserDetails (
		Agentfirstname
		,AgentLastname
		,AgentEmail
		,UserRole
		)
	SELECT Agentfirstname
		,AgentLastname
		,AgentEmail
		,[Associated Permission Level]
	FROM DE_NonAgentUsers_new
	WHERE [Associated Permission Level] = @RoleName

	SET @MindId1 = 1
	SET @MaxId1 = (
			SELECT MAX(Id)
			FROM #UserDetails
			)

	WHILE (@MindId1 <= @MaxId1)
	BEGIN
		SET @Agentfirstname = (
				SELECT Agentfirstname
				FROM #UserDetails
				WHERE Id = @MindId1
				)
		SET @AgentLastName = (
				SELECT AgentLastname
				FROM #UserDetails
				WHERE Id = @MindId1
				)
		SET @AgentEmail = (
				SELECT AgentEmail
				FROM #UserDetails
				WHERE Id = @MindId1
				)

		IF (@RoleName <> 'Default Agent')
		BEGIN
			IF NOT EXISTS (
					SELECT *
					FROM AppUser
					WHERE IdAccountGroup = 526
						AND Email = @AgentEmail
					)
			BEGIN
				INSERT INTO Appuser (
					Email
					,FirstName
					,LastName
					,[Password]
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,RecordType
					,DateCreated
					,AuthenticationToken
					,Active
					,LeadRoutingEnabled
					,IdNotificationPreference
					,DateUpdated
					)
				SELECT @AgentEmail
					,@Agentfirstname
					,@AgentLastName
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'de@123'), 2))
					,526
					,537
					,'537-admin'
					,3
					,GETDATE()
					,NEWID()
					,'Y'
					,'N'
					,1
					,GETDATE()

				SET @IdAppuser = SCOPE_IDENTITY()

				INSERT INTO AppUser_Contexts (
					IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,Name
					,IsDefault
					)
				SELECT IdAppuser
					,IdAccountGroup
					,IdAccount
					,CASE 
						WHEN Recordtype = 3
							THEN NULL
						ELSE IdRecord
						END
					,@RoleName
					,1
				FROM AppUser
				WHERE IdAppUser = @IdAppuser

				INSERT INTO AppUser_Context_Roles (
					IdAppusercontext
					,IdRole
					)
				SELECT IdAppusercontext
					,@IdRole
				FROM AppUser_Contexts
				WHERE IdAppUser = @IdAppuser
			END
		END
		ELSE
		BEGIN

			IF NOT EXISTS (
					SELECT *
					FROM AppUser
					WHERE IdAccountGroup = 526
						AND Email = @AgentEmail
					)
			BEGIN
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
					,(
						SELECT REPLACE(MAX(Idagent), RIGHT(MAX(Idagent), 2), '') + CAST((
									SELECT REPLACE(RIGHT(MAX(Idagent), 2), 0, '') + 1
									) AS VARCHAR)
						FROM Auxiliary_Agent
						WHERE IdWebsite = 526
						)
					,@Agentfirstname
					,@AgentLastName
					,@AgentEmail
					,'Y'
				
				SET @IdRecord = (
							SELECT MAX(Idagent)
							FROM Auxiliary_Agent
							WHERE IdWebsite = 526
							)

				EXEC usp_Cache_RefreshAgent

				INSERT INTO Appuser (
					Email
					,FirstName
					,LastName
					,[Password]
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,RecordType
					,DateCreated
					,AuthenticationToken
					,Active
					,LeadRoutingEnabled
					,IdNotificationPreference
					,DateUpdated
					)
				SELECT @AgentEmail
					,@Agentfirstname
					,@AgentLastName
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'de@123'), 2))
					,526
					,537
					,@IdRecord 
					,2
					,GETDATE()
					,NEWID()
					,'Y'
					,'Y'
					,3
					,GETDATE()

				SET @IdAppuser = SCOPE_IDENTITY()

				INSERT INTO AppUser_Contexts (
					IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,Name
					,IsDefault
					)
				SELECT IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,@RoleName
					,1
				FROM AppUser
				WHERE IdAppUser = @IdAppuser

				INSERT INTO AppUser_Context_Roles (
					IdAppusercontext
					,IdRole
					)
				SELECT IdAppusercontext
					,@IdRole
				FROM AppUser_Contexts
				WHERE IdAppUser = @IdAppuser
			END
		END

		SET @MindId1 = @MindId1 + 1
	END

	SET @MinId = @MinId + 1

	TRUNCATE TABLE #UserDetails
END