IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-mylisting-menuitem'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		,IsRoleSpecific
		)
	SELECT 'View Mylisting Menuitem'
		,'view-mylisting-menuitem'
		,'Listings'
		,0
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdPermission IN (
				SELECT IdPermission
				FROM Permissions
				WHERE [key] = 'view-mylisting-menuitem'
				)
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT IdRole
		,(
			SELECT IdPermission
			FROM Permissions
			WHERE [KEY] = 'view-mylisting-menuitem'
			)
	FROM RolePermissions
	WHERE IdPermission IN (
			SELECT IdPermission
			FROM Permissions
			WHERE [KEY] = 'view-mylisting'
			)
END
GO

DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('view-mylisting-menuitem')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 180
GO

