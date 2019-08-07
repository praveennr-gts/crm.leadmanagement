CREATE TABLE #GGSIR_Roles (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #GGSIR_Roles (
	IdRole
	,RoleName
	,IdWebsite
	)
SELECT DISTINCT R.IdRole
	,R.RoleName
	,R.IdWebsite
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 561

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,561
FROM #GGSIR_Roles CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 561
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #GGSIR_Roles CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 561

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #GGSIR_Roles CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 561

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #GGSIR_Roles CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #TTR_Roles (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #TTR_Roles (
	IdRole
	,RoleName
	,IdWebsite
	)
SELECT DISTINCT R.IdRole
	,R.RoleName
	,R.IdWebsite
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE AC.IdAccountGroup = 279

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,279
FROM #TTR_Roles CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 279
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #TTR_Roles CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 279

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #TTR_Roles CR ON ACR.IdRole = CR.IdRole
WHERE AC.IdAccountGroup = 279

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #TTR_Roles CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'disable-template-email-settings'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Disable Template Email Settings'
		,'disable-template-email-settings'
		,'Templates'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'disable-template-email-settings'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND @IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 561

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND @IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 279
	AND R.RoleName LIKE '%Agent%'
GO
