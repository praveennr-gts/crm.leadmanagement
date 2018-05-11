DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-expired-listing')