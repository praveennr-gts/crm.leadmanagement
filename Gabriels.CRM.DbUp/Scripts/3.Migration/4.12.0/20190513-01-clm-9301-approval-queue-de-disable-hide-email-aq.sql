DECLARE @ExistingAqPermission INT

SELECT @ExistingAqPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'aq-approval'

DELETE
FROM RolePermissions
WHERE IdPermission = @ExistingAqPermission

DELETE
FROM ViewsPermissions WHERE IdPermission = @ExistingAqPermission

DELETE
FROM [Permissions]
WHERE IdPermission = @ExistingAqPermission

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'aq-approval-email'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'AQ Approval Email'
		,'aq-approval-email'
		,'Projects'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'aq-approval-print'
		)
	INSERT INTO dbo.[Permissions] (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'AQ Approval Print'
		,'aq-approval-print'
		,'Projects'
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'aq-approval-print'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebSite = 526