IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-clearing-center-manager-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Has Clearing Center Manager Behavior'
		,'has-clearing-center-manager-behavior'
		,'Contacts'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-city-realty-manager-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Has City Realty Manager Behavior'
		,'has-city-realty-manager-behavior'
		,'Contacts'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'has-clearing-center-manager-behavior'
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
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'has-city-realty-manager-behavior'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.RoleName = 'City Realty Manager'
	AND R.IdWebsite = 526
GO

