INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT RP.IdRole
	,P.IdPermission
FROM [Roles] R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-template'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 562
	AND R.RoleName = 'Default Agent'
	AND RP.IdRole IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'view-mytemplates-option'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View MyTemplates Option'
		,'view-mytemplates-option'
		,'Templates'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-mytemplates-option'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT RP.IdRole
	,@IdPermission
FROM [RolePermissions] RP
INNER JOIN dbo.[Permissions] P ON RP.IdPermission = P.IdPermission
LEFT JOIN dbo.[RolePermissions] RP2 ON RP.IdRole = RP2.IdRole
	AND @IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL
	AND P.[Key] = 'view-template'

DELETE RP
FROM [Roles] R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-mytemplates-option'
INNER JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 562
	AND R.RoleName = 'Default Agent'
GO

