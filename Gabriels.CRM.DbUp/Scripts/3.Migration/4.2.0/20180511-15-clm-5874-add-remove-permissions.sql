DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Marketing Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-alert')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Marketing Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-lead')
