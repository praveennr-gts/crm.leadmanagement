IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-consultant-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'has-consultant-behavior'
		,'Has Consultant Behavior'
		,'Contacts'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'has-consultant-behavior'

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
	AND R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-manager-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'has-manager-behavior'
		,'Has Manager Behavior'
		,'Contacts'

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'has-manager-behavior'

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
	AND R.IdWebsite = 526
	AND R.RoleName IN (
		'Master Admin'
		,'City Realty Manager'
		,'Clearing Center Manager'
		)