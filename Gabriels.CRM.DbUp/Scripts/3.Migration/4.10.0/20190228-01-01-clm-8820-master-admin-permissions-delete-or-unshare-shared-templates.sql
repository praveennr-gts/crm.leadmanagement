IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'share-templates-with-everyone'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Share Templates With Everyone'
		,'share-templates-with-everyone'
		,'Templates'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'share-templates-with-specific-users'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Share Templates With Specific Users'
		,'share-templates-with-specific-users'
		,'Templates'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('share-templates-with-specific-users')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('share-templates-with-everyone')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName NOT LIKE '%Agent%'
GO
