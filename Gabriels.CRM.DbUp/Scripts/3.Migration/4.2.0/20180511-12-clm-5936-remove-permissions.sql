DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Assistant Administrator')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-agent-branding')