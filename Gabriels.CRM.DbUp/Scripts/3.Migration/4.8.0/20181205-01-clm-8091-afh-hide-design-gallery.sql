DECLARE @IdRole INT

SELECT @IdRole = IdRole
FROM Roles
WHERE RoleName = 'PMP – Agent'
	AND IdWebsite = 258

DELETE
FROM RolePermissions
WHERE IdRole = @IdRole
	AND IdPermission IN (
		SELECT IdPermission
		FROM Permissions
		WHERE [KEY] IN (
				'view-template'
				,'view-company-template'
				,'view-branding'
				,'view-listing-marketing'
				,'view-xcelerate-library-template'
				)
		)