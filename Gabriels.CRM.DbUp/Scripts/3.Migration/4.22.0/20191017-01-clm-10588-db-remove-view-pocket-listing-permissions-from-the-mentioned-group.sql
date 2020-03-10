DELETE  
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
				'City Realty Consultant'
				,'City Realty Manager'
				,'Clearing Center Manager'
				,'Clearing Center Consultant'
				)
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM [Permissions]
		WHERE PermissionName = 'View pocket Listing'
		)