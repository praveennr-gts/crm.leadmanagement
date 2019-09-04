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
WHERE AC.IdAccountGroup = 170
	AND CP.IdWebsite = 170

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,170
FROM #GGSIR_Roles CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 170
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #GGSIR_Roles CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 170

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #GGSIR_Roles CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 170
	AND CP.IdWebsite = 170

UPDATE AC
SET AC.[Name] = CR.RoleName
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #GGSIR_Roles CR ON ACR.IdRole = CR.IdRole_New
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 170
	AND CP.IdWebsite = 170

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