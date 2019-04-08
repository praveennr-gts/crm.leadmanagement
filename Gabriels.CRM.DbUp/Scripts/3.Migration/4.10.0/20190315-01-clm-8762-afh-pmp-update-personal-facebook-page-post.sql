IF NOT EXISTS (
		SELECT 1
		FROM Permissions
		WHERE [Key] = 'pmp-mk-approval'
		)
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	VALUES (
		'pmp-mk-approval'
		,'Pmp Mk Approval'
		,'Projects'
		)
GO

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [Key] = 'pmp-mk-approval'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT idrole
	,@IdPermission
FROM Roles
WHERE IdWebsite = 258
	AND RoleName = 'PMP – Agent'
	AND IdRole NOT IN (
		SELECT IdRole
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
		)