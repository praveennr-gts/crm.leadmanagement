DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'remove-tags')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'remove-tags')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin - 258')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'remove-tags')