DELETE RP
FROM Roles R
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.RoleName = 'TTR - Agent'
	AND R.IdWebsite = 279
	AND P.[Key] = 'add-edit-templates'
GO