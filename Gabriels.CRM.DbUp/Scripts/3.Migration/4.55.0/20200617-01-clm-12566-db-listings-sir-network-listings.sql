UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSIRNetworkListings', 'true')
WHERE IdAccountGroup = 10

CREATE TABLE #Agavesir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Agavesir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 287

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,287
FROM #Agavesir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 287
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Agavesir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 287

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Agavesir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 287

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Agavesir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL


CREATE TABLE #Alliancesir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Alliancesir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 225

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,225
FROM #Alliancesir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 225
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Alliancesir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 225

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Alliancesir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 225

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Alliancesir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL


CREATE TABLE #Artisansir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Artisansir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 346

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,346
FROM #Artisansir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 346
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Artisansir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 346

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Artisansir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 346

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Artisansir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Atlanticsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Atlanticsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 537

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,537
FROM #Atlanticsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 537
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Atlanticsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 537

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Atlanticsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 537

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Atlanticsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Kupersir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Kupersir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 452

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,452
FROM #Kupersir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 452
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Kupersir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 452

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Kupersir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 452

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Kupersir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Lenihansir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Lenihansir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 223

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,223
FROM #Lenihansir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 223
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Lenihansir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 223

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Lenihansir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 223

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Lenihansir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Dbsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Dbsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 375

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,375
FROM #Dbsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 375
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Dbsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 375

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Dbsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 375

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Dbsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Forestsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Forestsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 243

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,243
FROM #Forestsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 243
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Forestsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 243

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Forestsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 243

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Forestsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Glaciersir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Glaciersir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 222

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,222
FROM #Glaciersir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 222
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Glaciersir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 222

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Glaciersir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 222

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Glaciersir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Gulftobaysir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Gulftobaysir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 406

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,406
FROM #Gulftobaysir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 406
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Gulftobaysir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 406

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Gulftobaysir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 406

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Gulftobaysir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Klsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Klsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 274

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,274
FROM #Klsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 274
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Klsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 274

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Klsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 274

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Klsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Listsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Listsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 479

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,479
FROM #Listsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 479
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Listsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 479

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Listsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 479

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Listsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Livsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Livsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 491

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,491
FROM #Livsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 491
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Livsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 491

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Livsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 491

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Livsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Maltasir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Maltasir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 352

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,352
FROM #Maltasir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 352
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Maltasir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 352

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Maltasir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 352

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Maltasir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Marketplacesir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Marketplacesir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 458

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,458
FROM #Marketplacesir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 458
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Marketplacesir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 458

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Marketplacesir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 458

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Marketplacesir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Pacificsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Pacificsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 272

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,272
FROM #Pacificsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 272
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Pacificsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 272

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Pacificsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 272

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Pacificsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Prsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Prsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 310

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,310
FROM #Prsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 310
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Prsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 310

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Prsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 310

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Prsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Soleilsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Soleilsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 453

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,453
FROM #Soleilsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 453
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Soleilsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 453

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Soleilsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 453

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Soleilsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Streetsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Streetsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 469

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,469
FROM #Streetsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 469
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Streetsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 469

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Streetsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 469

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Streetsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Summitsir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Summitsir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 280

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,280
FROM #Summitsir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 280
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Summitsir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 280

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Summitsir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 280

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Summitsir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Turkscaicossir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Turkscaicossir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 295

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,295
FROM #Turkscaicossir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 295
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Turkscaicossir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 295

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Turkscaicossir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 295

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Turkscaicossir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Usvisir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Usvisir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 478

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,478
FROM #Usvisir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 478
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Usvisir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 478

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Usvisir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 478

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Usvisir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Venturesir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Venturesir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 470

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,470
FROM #Venturesir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 470
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Venturesir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 470

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Venturesir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 470

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Venturesir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Warrenlewis_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Warrenlewis_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 328

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,328
FROM #Warrenlewis_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 328
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Warrenlewis_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 328

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Warrenlewis_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 328

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Warrenlewis_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

CREATE TABLE #Wssir_Roles_CLM_12596 (
	IdRole INT
	,RoleName VARCHAR(255)
	,IdWebsite INT
	,IdRole_New INT
	)

INSERT INTO #Wssir_Roles_CLM_12596 (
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
	AND CP.IdWebsite = 338

INSERT INTO Roles (
	RoleName
	,IdWebsite
	)
SELECT CR.RoleName
	,338
FROM #Wssir_Roles_CLM_12596 CR
LEFT JOIN Roles R ON CR.RoleName = R.RoleName
	AND R.IdWebsite = 338
WHERE R.IdRole IS NULL

UPDATE CR
SET CR.IdRole_New = R.IdRole
FROM #Wssir_Roles_CLM_12596 CR
INNER JOIN Roles R ON CR.RoleName = R.RoleName
WHERE R.IdWebsite = 338

UPDATE ACR
SET ACR.IdRole = CR.IdRole_New
FROM AppUser_Contexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN #Wssir_Roles_CLM_12596 CR ON ACR.IdRole = CR.IdRole
INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
	AND AC.IdAccountGroup = CP.IdAccountGroup
WHERE AC.IdAccountGroup = 10
	AND CP.IdWebsite = 338

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT CR.IdRole_New
	,RP.IdPermission
FROM #Wssir_Roles_CLM_12596 CR
INNER JOIN RolePermissions RP ON CR.IdRole = RP.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = CR.IdRole_New
	AND RP.IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-sir-network-listings'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	VALUES (
		'View Sir Network Listings'
		,'view-sir-network-listings'
		,'Listings'
		)
END

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-sir-network-listings'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite IN (
		198
		,222
		,223
		,225
		,243
		,258
		,272
		,274
		,280
		,287
		,295
		,310
		,328
		,338
		,346
		,352
		,375
		,406
		,412
		,452
		,453
		,458
		,469
		,470
		,478
		,479
		,491
		,537
		,561
		,570
		,616
		)
	AND RP.IdRole IS NULL