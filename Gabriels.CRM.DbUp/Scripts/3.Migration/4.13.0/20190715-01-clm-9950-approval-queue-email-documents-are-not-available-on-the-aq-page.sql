IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'AQ Email – Approval Person'
			AND IdWebsite = 562
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'AQ Email – Approval Person'
		,562

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'AQ Print – Approval Person'
			AND IdWebsite = 562
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'AQ Print – Approval Person'
		,562

DECLARE @IdRole_Email INT
	,@IdRole_Print INT

SELECT @IdRole_Email = IdRole
FROM Roles
WHERE IdWebsite = 562
	AND RoleName = 'AQ Email – Approval Person'

SELECT @IdRole_Print = IdRole
FROM Roles
WHERE IdWebsite = 562
	AND RoleName = 'AQ Print – Approval Person'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole_Email
	,RP.IdPermission
FROM Roles R
INNER JOIN RolePermissions RP ON RP.IdRole = R.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = @IdRole_Email
	AND RP2.IdPermission = RP.IdPermission
WHERE R.RoleName = 'Master Admin'
	AND R.IdWebsite = 562
	AND RP2.IdPermission IS NULL

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole_Print
	,RP.IdPermission
FROM Roles R
INNER JOIN RolePermissions RP ON RP.IdRole = R.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = @IdRole_Print
	AND RP2.IdPermission = RP.IdPermission
WHERE R.RoleName = 'Master Admin'
	AND R.IdWebsite = 562
	AND RP2.IdPermission IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'aq-print-task-admin'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'AQ Print Task Admin'
		,'aq-print-task-admin'
		,'Projects'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'aq-email-task-admin'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'AQ Email Task Admin'
		,'aq-email-task-admin'
		,'Projects'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'aq-task-admin'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.[RolePermissions] R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'aq-print-task-admin'
		,'aq-email-task-admin'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdPermission = @IdPermission

DELETE RP
FROM [RolePermissions] RP
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE RP.IdRole = @IdRole_Email
	AND P.[Key] = 'aq-print-task-admin'

DELETE RP
FROM [RolePermissions] RP
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE RP.IdRole = @IdRole_Print
	AND P.[Key] = 'aq-email-task-admin'

UPDATE ACR
SET ACR.IdRole = @IdRole_Email
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
WHERE AC.IdAccountGroup = 562
	AND A.Email = 'cvincent@corenyc.com'

UPDATE ACR
SET ACR.IdRole = @IdRole_Print
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
WHERE AC.IdAccountGroup = 562
	AND A.Email = 'vlippman@corenyc.com'
GO

