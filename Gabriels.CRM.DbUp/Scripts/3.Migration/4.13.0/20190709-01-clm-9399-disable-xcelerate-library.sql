DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND P.[Key] = 'view-xcelerate-library-template'
GO
