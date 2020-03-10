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
		WHERE [Key] = 'edit-template-email-settings-custom-sender'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Edit Template Email Settings Custom Sender'
		,'edit-template-email-settings-custom-sender'
		,'Templates'

DECLARE @IdPermission INT
	,@IdPermission_Template INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'edit-template-email-settings-custom-sender'

SELECT @IdPermission_Template = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-template'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
INNER JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission_Template
LEFT JOIN dbo.[RolePermissions] RP2 ON R.IdRole = RP2.IdRole
	AND @IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL
	AND 1 = CASE 
		WHEN (
				R.IdWebsite = 279
				AND R.RoleName IN (
					'Default Agent'
					,'TTR - Agent'
					)
				)
			OR R.IdWebsite = 561
			THEN 0
		ELSE 1
		END
GO
