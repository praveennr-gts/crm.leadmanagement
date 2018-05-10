DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Admin - General Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'create-groups-teams')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Admin - General Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'download-contact')