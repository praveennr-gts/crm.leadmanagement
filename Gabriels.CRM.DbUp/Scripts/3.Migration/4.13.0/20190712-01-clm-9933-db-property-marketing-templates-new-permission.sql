CREATE TABLE #Core_Roles (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Core_Roles (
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
WHERE AC.IdAccountGroup = 562

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,562
FROM #Core_Roles CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 562
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Core_Roles CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 562

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Core_Roles CR ON ACR.IdRole = CR.IdRole
WHERE AC.IdAccountGroup = 562

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Core_Roles CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'view-property-marketing-pdf'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Property Marketing Pdf'
		,'view-property-marketing-pdf'
		,'Templates'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-property-marketing-pdf'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'Master Admin'
	AND R.IdWebsite = 562
GO
