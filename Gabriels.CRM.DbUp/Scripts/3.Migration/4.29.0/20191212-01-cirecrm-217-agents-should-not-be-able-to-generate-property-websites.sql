DELETE RP
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'property-website'
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName IN (
		'Default Agent'
		,'Default Agent NYC'
		)
GO
