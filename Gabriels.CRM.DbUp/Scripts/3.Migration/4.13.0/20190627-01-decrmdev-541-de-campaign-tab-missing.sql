DELETE
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
				'CIty realty consultant'
				,'City realty manager'
				)
			AND IdWebsite = 526
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM Permissions
		WHERE [key] IN (
				'view-listing-alert'
				,'view-mass-email-details'
				)
		)