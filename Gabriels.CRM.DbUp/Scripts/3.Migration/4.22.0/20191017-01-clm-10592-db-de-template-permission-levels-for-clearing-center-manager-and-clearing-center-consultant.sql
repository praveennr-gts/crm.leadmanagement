IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE PermissionName = 'Create Template From Blank Theme'
		)
	INSERT INTO [Permissions] (PermissionName,[key],Category,IsRoleSpecific)
	SELECT 'Create Template From Blank Theme'
		,'create-template-from-blank-theme'
		,'Templates'
		,0

GO

INSERT INTO RolePermissions
SELECT a.IdRole
	,(
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'Create Template From Blank Theme'
		)
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = (
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'Create Template From Blank Theme'
		)
LEFT JOIN [Permissions] c ON b.IdPermission = c.IdPermission
	AND c.PermissionName = 'Create Template From Blank Theme'
WHERE RoleName NOT IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
	AND c.IdPermission IS NULL
	AND a.IdRole NOT IN(Select IdRole FROM Roles Where IdWebsite=258 AND RoleName='PMP – Agent')

GO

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
		WHERE PermissionName = 'View MyTemplates Option'
		)

GO

INSERT INTO RolePermissions
SELECT a.IdRole
	,(
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'View Listing Marketing'
		)
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = (
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'View Listing Marketing'
		)
LEFT JOIN [Permissions] c ON b.IdPermission = c.IdPermission
	AND c.PermissionName = 'View Listing Marketing'
WHERE IdWebsite = 526
	AND RoleName IN (
		'City Realty Manager'
		,'Clearing Center Manager'
		)
	AND c.IdPermission IS NULL

GO

INSERT INTO RolePermissions 
SELECT a.IdRole
	,(
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'View Company Template'
		)
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = (
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'View Company Template'
		)
LEFT JOIN [Permissions] c ON b.IdPermission = c.IdPermission
	AND c.PermissionName = 'View Company Template'
WHERE IdWebsite = 526
	AND RoleName IN (
		'City Realty Manager'
		,'Clearing Center Manager'
		)
	AND c.IdPermission IS NULL

GO

INSERT INTO RolePermissions 
SELECT a.IdRole
	,(
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'view city realty template'
		)
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = (
		SELECT IdPermission
		FROM Permissions
		WHERE PermissionName = 'view city realty template'
		)
LEFT JOIN [Permissions] c ON b.IdPermission = c.IdPermission
	AND c.PermissionName = 'view city realty template'
WHERE IdWebsite = 526
	AND RoleName IN (
		'City Realty Manager'
		,'Clearing Center Manager'
		,'City Realty Consultant'
		,'Clearing Center Consultant'
		)
	AND c.IdPermission IS NULL

GO

DELETE
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
				)
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM [Permissions]
		WHERE PermissionName = 'add edit templates'
		) 

GO

DELETE
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
				)
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM [Permissions]
		WHERE PermissionName = 'delete template'
		) 

GO

DELETE
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
				)
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM [Permissions]
		WHERE PermissionName = 'view company template'
		) 

GO

DELETE
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
				)
		)
	AND IdPermission IN (
		SELECT IdPermission
		FROM [Permissions]
		WHERE PermissionName = 'view listing marketing'
		) 
