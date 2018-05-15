DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-company-images')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-download-agent-listing-images')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-download-agent-headshot')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-agent-marketing-images')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-charts-images')
