INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT RP.IdRole
	,P1.IdPermission
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
	AND P.[Key] = 'add-edit-templates'
LEFT JOIN Permissions P1 ON P1.[Key] = 'add-templates'
LEFT JOIN RolePermissions RP1 ON RP1.IdRole = RP.IdRole
	AND RP1.IdPermission = P1.IdPermission
WHERE RP1.IdRole IS NULL
	AND RP1.IdPermission IS NULL
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT RP.IdRole
	,P1.IdPermission
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
	AND P.[Key] = 'add-edit-templates'
LEFT JOIN Permissions P1 ON P1.[Key] = 'edit-templates'
LEFT JOIN RolePermissions RP1 ON RP1.IdRole = RP.IdRole
	AND RP1.IdPermission = P1.IdPermission
WHERE RP1.IdRole IS NULL
	AND RP1.IdPermission IS NULL
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
WHERE P.[Key] = 'add-edit-templates'
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
INNER JOIN roles R ON RP.IdRole = R.IdRole
WHERE P.[Key] = 'add-templates'
	AND R.IdWebsite = 170
	AND R.RoleName = 'Default Agent'
GO

DELETE Permissions
WHERE [Key] = 'add-edit-templates'
GO