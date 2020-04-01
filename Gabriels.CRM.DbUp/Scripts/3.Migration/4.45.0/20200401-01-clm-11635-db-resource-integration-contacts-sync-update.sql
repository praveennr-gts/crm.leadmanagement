IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'can-sync-with-resource'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Can Sync With Resource'
		,'can-sync-with-resource'
		,'Sync'
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'can-sync-with-resource'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite = 526
AND R.RoleName = 'Default Agent'
