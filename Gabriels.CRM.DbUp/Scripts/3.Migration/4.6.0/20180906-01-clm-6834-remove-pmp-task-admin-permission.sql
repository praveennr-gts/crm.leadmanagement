DELETE
FROM RolePermissions
WHERE IDROLE IN (
		SELECT IDROLE
		FROM ROLES
		WHERE ROLENAME IN (
				'AOD - Assistant'
				,'Assistant Administrator'
				,'PMP – Agent'
				,'PMP – Designer'
				)
		)
	AND IDPERMISSION = (
		SELECT IDPERMISSION
		FROM PERMISSIONS
		WHERE [KEY] = 'pmp-task-admin'
		)