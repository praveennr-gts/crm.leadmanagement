DELETE RP
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'view-lead-assignment-widget'
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Manager'
		,'City Realty Consultant'
		)
GO
