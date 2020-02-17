DELETE RP
FROM RolePermissions RP
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
INNER JOIN Roles R ON RP.IdRole = R.IdRole
WHERE P.[Key] = 'view-mytemplates-option'
	AND R.IdWebsite = 526
	AND R.RoleName = 'Default Agent'
GO
