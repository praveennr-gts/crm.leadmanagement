IF DB_NAME() = 'CRM_Dev'
BEGIN

CREATE TABLE #temp (
	Id INT IDENTITY(1, 1)
	,FirstName VARCHAR(50)
	,LastName VARCHAR(50)
	,AgentId VARCHAR(50)
	,IdAccount INT
	,Email VARCHAR(150)
	)

TRUNCATE TABLE #temp

INSERT INTO #temp (
	FirstName
	,LastName
	,AgentId
	,IdAccount
	,Email
	)
SELECT TOP 10 AgentNameFirst
	,AgentNameLast
	,IdAgent
	,CA.IdAccount
	,AgentEmail
FROM Cache_Agent CA
INNER JOIN Cache_ParentAccounts CP ON CA.IdAccount = CP.IdAccount
WHERE CA.IdAccountGroup = 526
	AND CP.IdAccountGroup = 526
	AND CP.IdParentAccount = 3
	AND CA.IdWebsite = 526
ORDER BY IdAgent DESC

DECLARE @IdAppuser INT
	,@MinId INT
	,@MaxId INT
	,@IdAgentId VARCHAR(50)
	,@IdAccount INT
	,@IdAppuserContext INT
	,@AgentRoleId INT
	,@AgentEmail VARCHAR(150)

SELECT @AgentRoleId = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

SET @MinId = 1
SET @MaxId = (
		SELECT MAX(Id)
		FROM #temp
		)

WHILE (@MinId <= @MaxId)
BEGIN
	SELECT @IdAgentId = AgentId
		,@IdAccount = IdAccount
		,@AgentEmail = Email
	FROM #temp
	WHERE ID = @MinId

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM AppUser
			WHERE @AgentEmail = Email
			)
	BEGIN
		INSERT INTO Appuser (
			Email
			,Firstname
			,Lastname
			,[Password]
			,IdAccountgroup
			,IdAccount
			,IdRecord
			,RecordType
			,DateCreated
			,AuthenticationToken
			,Active
			,LeadRoutingEnabled
			,IdNotificationPreference
			)
		SELECT Email
			,Firstname
			,Lastname
			,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'DE@123'), 2))
			,526
			,IdAccount
			,LOWER(AgentId)
			,2
			,GETDATE()
			,NEWID()
			,'Y'
			,'Y'
			,1
		FROM #temp
		WHERE Id = @MinId

		SET @IdAppuser = SCOPE_IDENTITY()

		INSERT INTO AppUser_Contexts (
			IdAppUser
			,IdAccountGroup
			,IdAccount
			,IdAgent
			,[Name]
			,IsDefault
			)
		SELECT @IdAppuser
			,526
			,@IdAccount
			,@IdAgentId
			,'Default Agent'
			,1

		SET @IdAppuserContext = SCOPE_IDENTITY()

		INSERT INTO AppUser_Context_Roles (
			IdAppUserContext
			,IdRole
			)
		SELECT @IdAppuserContext
			,@AgentRoleId
	END

	SET @MinId = @MinId + 1
END

END