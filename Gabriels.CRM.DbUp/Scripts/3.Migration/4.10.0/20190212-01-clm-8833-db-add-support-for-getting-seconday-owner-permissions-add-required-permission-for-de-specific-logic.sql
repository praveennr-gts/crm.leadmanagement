UPDATE Roles
SET RoleName = 'Clearing Center Manager'
WHERE RoleName = 'E-team member'
	AND IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Roles]
		WHERE RoleName = 'Clearing Center Consultant'
			AND IdWebsite = 526
		)
	INSERT INTO dbo.Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Clearing Center Consultant'
		,526
GO

DECLARE @IdRole INT

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Clearing Center Consultant'

SELECT @IdRole IdRole
	,RP.IdPermission
INTO #Permissions
FROM Roles R
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Clearing Center Manager'
	AND P.[Key] NOT IN ('assign-contact-with-clearing-center-consultant')

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,R.IdPermission
FROM #Permissions R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND R.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-agent'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With Agent'
		,'assign-contact-with-agent'
		,'Contacts'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'access-broker-agents'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Access Broker Agents'
		,'access-broker-agents'
		,'Contacts'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-clearing-center-consultant-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Has Clearing Center Consultant Behaviour'
		,'has-clearing-center-consultant-behavior'
		,'Contacts'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-city-realty-consultant-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Has City Realty Consultant Behaviour'
		,'has-city-realty-consultant-behavior'
		,'Contacts'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-city-realty-consultant'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With City Realty Consultant'
		,'assign-contact-with-city-realty-consultant'
		,'Contacts'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'assign-contact-with-city-realty-consultant'
		,'assign-contact-with-agent'
		,'access-broker-agents'
		,'has-clearing-center-consultant-behavior'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'Clearing Center Consultant'
	AND R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'assign-contact-with-clearing-center-consultant'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Assign Contact With Clearing Center Consultant'
		,'assign-contact-with-clearing-center-consultant'
		,'Contacts'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'assign-contact-with-clearing-center-consultant'
		,'assign-contact-with-city-realty-consultant'
		,'assign-contact-with-agent'
		,'access-broker-agents'
		,'has-clearing-center-consultant-behavior'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN (
		'Clearing Center Manager'
		)
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'assign-contact-with-agent'
		,'access-broker-agents'
		,'has-city-realty-consultant-behavior'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN ('City Realty Consultant')
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'assign-contact-with-agent'
		,'assign-contact-with-city-realty-consultant'
		,'access-broker-agents'
		,'has-city-realty-consultant-behavior'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN ('City Realty Manager')
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'assign-contact-with-clearing-center-consultant'
		,'assign-contact-with-city-realty-consultant'
		,'assign-contact-with-agent'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName IN (
		'Master Admin'
		)
	AND R.IdWebsite = 526

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE AssignmentType = 'clearing-center'
			AND IdWebsite = 526
		)
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT 526
		,'clearing-center'
		,IdRole
	FROM Roles
	WHERE IdWebsite = 526
		AND RoleName = 'Clearing Center Consultant'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactSecondaryOwners
		WHERE AssignmentType = 'city-realty'
			AND IdWebsite = 526
		)
	INSERT INTO Configuration_ContactSecondaryOwners (
		IdWebsite
		,AssignmentType
		,IdRole
		)
	SELECT 526
		,'city-realty'
		,R.IdRole
	FROM Roles R
	WHERE IdWebsite = 526
		AND RoleName = 'City Realty Consultant'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('delete-contact')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'Clearing Center Consultant'
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('delete-contact')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'Clearing Center Manager'
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('delete-contact')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'City Realty Consultant'
	AND R.IdWebsite = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('delete-contact')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'City Realty Manager'
	AND R.IdWebsite = 526
GO
/*
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Auxiliary_Agent
		WHERE IdAgent = '537-AUXCityRealtyConsultant'
			AND IdAccountGroup = 526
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
		,'537-AUXCityRealtyConsultant'
		,'City Realty Consultant'
		,'Test'
		,'cityrealtyconsultant@mail.com'
		,'Y'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Cache_Agent
		WHERE IdAgent = '537-AUXCityRealtyConsultant'
			AND IdAccountGroup = 526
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
		)
	SELECT 'Brokers'
		,537
		,526
		,526
		,'537-AUXCityRealtyConsultant'
		,'City Realty Consultant'
		,'Test'
		,'cityrealtyconsultant@mail.com'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Auxiliary_Agent
		WHERE IdAgent = '537-AUXClearingCenterConsultant'
			AND IdAccountGroup = 526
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
		,'537-AUXClearingCenterConsultant'
		,'Clearing Center Consultant'
		,'Test'
		,'clearingcenterconsultant@mail.com'
		,'Y'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Cache_Agent
		WHERE IdAgent = '537-AUXClearingCenterConsultant'
			AND IdAccountGroup = 526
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
		)
	SELECT 'Brokers'
		,537
		,526
		,526
		,'537-AUXClearingCenterConsultant'
		,'Clearing Center Consultant'
		,'Test'
		,'clearingcenterconsultant@mail.com'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser
		WHERE Email = 'cityrealtyconsultant@mail.com'
		)
	INSERT INTO Appuser (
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
		,DateUpdated
		)
	SELECT 'cityrealtyconsultant@mail.com'
		,'City Realty'
		,'Consultant'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'realtyconsultant'), 2))
		,526
		,537
		,'537-AUXCityRealtyConsultant'
		,5
		,GETDATE()
		,authenticationtoken = 'a2419E207-277E-49A3-BD46-FE0D43B4B816'
		,'Y'
		,GETDATE()
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser
		WHERE Email = 'clearingcenterconsultant@mail.com'
		)
	INSERT INTO Appuser (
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
		,DateUpdated
		)
	SELECT 'clearingcenterconsultant@mail.com'
		,'Clearing Center'
		,'Consultant'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'centerconsultant'), 2))
		,526
		,537
		,'537-AUXClearingCenterConsultant'
		,5
		,GETDATE()
		,authenticationtoken = 'CB3C3B10-5582-4DBC-945C-A7783FB83E3C'
		,'Y'
		,GETDATE()
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser
		WHERE Email = 'decityrealty-manager'
		)
	INSERT INTO Appuser (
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
		,DateUpdated
		)
	SELECT 'decityrealty-manager'
		,'City Realty'
		,'Manager'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'realtymanager'), 2))
		,526
		,537
		,''
		,5
		,GETDATE()
		,authenticationtoken = 'D613892D-4B2F-4956-93C3-EB67C62B60B4'
		,'Y'
		,GETDATE()
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser
		WHERE Email = 'declearingcenter-manager'
		)
	INSERT INTO Appuser (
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
		,DateUpdated
		)
	SELECT 'declearingcenter-manager'
		,'Clearing Center'
		,'Manager'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'centermanager'), 2))
		,526
		,537
		,''
		,5
		,GETDATE()
		,authenticationtoken = '6291447F-3EA4-42A8-8D83-9E152D049D85'
		,'Y'
		,GETDATE()
GO

DECLARE @IdAppuser INT
	,@IdRole INT
	,@IdAppuserContext INT

SELECT @IdAppuser = IdAppUser
FROM Appuser
WHERE Email = 'cityrealtyconsultant@mail.com'

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppuser
		)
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
		,537
		,'537-AUXCityRealtyConsultant'
		,'Default Agent'
		,1

SELECT @IdAppuserContext = IdAppuserContext
FROM AppUser_Contexts
WHERE IdAppUser = @IdAppuser

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Context_Roles
		WHERE IdAppuserContext = @IdAppuserContext
			AND IdRole = @IdRole
		)
	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppuserContext
		,@IdRole

SELECT @IdAppuser = IdAppUser
FROM Appuser
WHERE Email = 'clearingcenterconsultant@mail.com'

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppuser
		)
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
		,537
		,'537-AUXClearingCenterConsultant'
		,'Default Agent'
		,1

SELECT @IdAppuserContext = IdAppuserContext
FROM AppUser_Contexts
WHERE IdAppUser = @IdAppuser

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Context_Roles
		WHERE IdAppuserContext = @IdAppuserContext
			AND IdRole = @IdRole
		)
	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppuserContext
		,@IdRole

SELECT @IdAppuser = IdAppUser
FROM Appuser
WHERE Email = 'decityrealty-manager'

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppuser
		)
	INSERT INTO AppUser_Contexts (
		IdAppUser
		,IdAccountGroup
		,IdAccount
		,[Name]
		,IsDefault
		)
	SELECT @IdAppuser
		,526
		,537
		,'Default Agent'
		,1

SELECT @IdAppuserContext = IdAppuserContext
FROM AppUser_Contexts
WHERE IdAppUser = @IdAppuser

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Context_Roles
		WHERE IdAppuserContext = @IdAppuserContext
			AND IdRole = @IdRole
		)
	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppuserContext
		,@IdRole

SELECT @IdAppuser = IdAppUser
FROM Appuser
WHERE Email = 'declearingcenter-manager'

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppuser
		)
	INSERT INTO AppUser_Contexts (
		IdAppUser
		,IdAccountGroup
		,IdAccount
		,[Name]
		,IsDefault
		)
	SELECT @IdAppuser
		,526
		,537
		,'Default Agent'
		,1

SELECT @IdAppuserContext = IdAppuserContext
FROM AppUser_Contexts
WHERE IdAppUser = @IdAppuser

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Context_Roles
		WHERE IdAppuserContext = @IdAppuserContext
			AND IdRole = @IdRole
		)
	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppuserContext
		,@IdRole
GO
*/