DELETE RP
FROM Roles R
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.RoleName IN('City Realty Consultant','City Realty Manager')
	AND R.IdWebsite = 526
	AND P.[Key] = 'view-xcelerate-library-template'
GO