UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewListingsWidget', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 10
	AND IdAccount = 3336

INSERT INTO RolePermissions
SELECT a.IdRole
	,(
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'view followup lead'
		)
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = (
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'view followup lead'
		)
LEFT JOIN [Permissions] c ON b.IdPermission = c.IdPermission
	AND c.PermissionName = 'view followup lead'
WHERE RoleName IN (
		'Master Admin'
		,'Default Agent'
		)
	AND IdWebsite = 0
	AND c.IdPermission IS NULL