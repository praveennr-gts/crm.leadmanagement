DECLARE @IdRole INT
	,@IdPermission INT

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Master Admin'

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [Key] = 'set-cross-marketing-templates'

DELETE
FROM RolePermissions
WHERE IdPermission = @IdPermission
	AND IdRole <> @IdRole