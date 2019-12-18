IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'view-team-users'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-team-users'
		,'View Team Users'
		,'Settings Users'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-team-users'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
LEFT JOIN dbo.[RolePermissions] RP2 ON R.IdRole = RP2.IdRole
	AND @IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL
	AND P.[Key] = 'manage-users'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'view-non-team-users'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-non-team-users'
		,'View Non Team Users'
		,'Settings Users'

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-non-team-users'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
LEFT JOIN dbo.[RolePermissions] RP2 ON R.IdRole = RP2.IdRole
	AND @IdPermission = RP2.IdPermission
WHERE RP2.IdRole IS NULL
	AND P.[Key] = 'manage-users'
	AND (
		R.IdWebsite != 170
		OR R.RoleName != 'Assistant Administrator'
		)
GO
