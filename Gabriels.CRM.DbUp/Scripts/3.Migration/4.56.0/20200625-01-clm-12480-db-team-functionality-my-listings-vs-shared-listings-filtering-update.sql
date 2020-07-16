DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-shared-listings'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.RoleName IN (
		'Admin - General Manager'
		,'Assistant Administrator'
		,'Company - Admin'
		,'Marketing Admin'
		,'Master Admin'
		,'Office - Admin'
		,'Region - Admin'
		,'Region Admin'
		)
GO