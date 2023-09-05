SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Refresh_SIR_NewAgents]
AS
BEGIN
	DECLARE @MinId INT
		,@MaxId INT
		,@IdAppuser INT
		,@Email VARCHAR(200)
		,@IdRole INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AuthenticationToken NVARCHAR(300)

	DROP TABLE

	IF EXISTS #Temp
		CREATE TABLE #TEMP (
			Id INT Identity(1, 1)
			,IdWebsite INT
			,IdAgent VARCHAR(500)
			,Firstname VARCHAR(500)
			,Lastname VARCHAR(500)
			,Email VARCHAR(500)
			,IdAccountgroup INT
			,IdAccount INT
			,GTSAgentId VARCHAR(200)
			,AccountHierarchy VARCHAR(200)
			)

	INSERT INTO #TEMP (
		IdWebsite
		,IdAgent
		,Firstname
		,Lastname
		,Email
		,IdAccountgroup
		,IdAccount
		,GTSAgentId
		,AccountHierarchy
		)
	SELECT TOP 500 a.IdWebsite
		,a.IdAgent
		,a.AgentNameFirst
		,a.AgentNameLast
		,a.AgentEmail
		,a.IdAccountGroup
		,a.IdAccount
		,a.GTSAgentId
		,a.AccountHierarchy
	FROM Cache_Agent a WITH (NOLOCK)
	LEFT JOIN [vw_AppUser_AppUserContexts] b WITH (NOLOCK) ON (
			a.AgentEmail = b.Email
			OR a.IdAgent = b.IdAgent
			)
		AND b.Active = 'Y'
	WHERE b.IdAppUser IS NULL
		AND a.IdAccountGroup = 10
		AND a.idwebsite = 180
		AND a.AgentEmail NOT LIKE '%^%'
		AND a.AgentEmail IS NOT NULL
		AND ISNULL(a.AgentEmail, '') <> ''
		--AND a.AgentNameFirst LIKE 'a%'
		AND a.AgentEmail IN (
			SELECT AgentEmail
			FROM Cache_Agent
			WHERE a.IdWebsite NOT IN (
					288
					,398
					,395
					,561
					)
			)
		AND a.IdAgent IN (
			SELECT IdAgent
			FROM Cache_Agent
			WHERE a.IdWebsite NOT IN (
					288
					,398
					,395
					,561
					)
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM #TEMP
			)
	BEGIN
		SET @MinId = 1
		SET @MaxId = (
				SELECT MAX(Id)
				FROM #TEMP
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @Email = (
					SELECT Email
					FROM #TEMP
					WHERE Id = @MinId
					)
			SET @IdAccountGroup = (
					SELECT IdAccountGroup
					FROM #TEMP
					WHERE Id = @MinId
					)
			SET @IdAccount = (
					SELECT IdAccount
					FROM #TEMP
					WHERE Id = @MinId
					)

			IF NOT EXISTS (
					SELECT TOP 1 1
					FROM vw_AppUser_AppUserContexts
					WHERE Email = @Email
						AND IdAccountGroup = @IdAccountGroup
						AND IdAccount = @IdAccount
					)
			BEGIN
				INSERT INTO Appuser (
					Email
					,Firstname
					,Lastname
					,[Password]
					,DAtecreated
					,AuthenticationToken
					,Active
					,Leadroutingenabled
					,IdnotificationPreference
					,DAteupdated
					)
				SELECT Email
					,Firstname
					,Lastname
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'Sir@123'), 2))
					,GETDATE()
					,NEWID()
					,'Y'
					,'Y'
					,1
					,GETDATE()
				FROM #TEMP
				WHERE Id = @MinId

				SET @IdAppuser = SCOPE_IDENTITY()

				INSERT INTO AppUser_Contexts (
					IdAppuser
					,IdAccountgroup
					,IdAccount
					,IdAgent
					,Name
					,AccountHierarchy
					,RecordType
					,IsDefault
					,IsActive
					)
				SELECT @IdAppuser
					,IdAccountgroup
					,IdAccount
					,IdAgent
					,'Default Agent'
					,AccountHierarchy
					,2
					,1
					,1
				FROM #TEMP
				WHERE Id = @MinId

				SET @IdRole = (
						SELECT IdRole
						FROM Roles
						WHERE IdWebsite = 180
							AND RoleName = 'Default Agent'
						)

				INSERT INTO AppUser_Context_Roles (
					IdAppuserContext
					,IdRole
					)
				SELECT IdAppuserContext
					,@IdRole
				FROM AppUser_Contexts
				WHERE IdAppUser = @IdAppuser

				INSERT INTO UserActivateDeactivateLogs (
					IdAppuser
					,Active
					,LoggedDate
					)
				SELECT @IdAppuser
					,'Y'
					,GETDATE()

				SELECT @AuthenticationToken = AuthenticationToken
				FROM Appuser
				WHERE IdAppuser = @IdAppuser

				INSERT INTO Appuser_TemporaryLoginTokenDetails (
					IdAppUser
					,Token
					,AuthenticationToken
					)
				SELECT @IdAppuser
					,NEWID()
					,@AuthenticationToken
			END

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_SIR_NewAgents
	TO [crm]