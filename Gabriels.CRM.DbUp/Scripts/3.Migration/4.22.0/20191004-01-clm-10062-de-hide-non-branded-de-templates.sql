DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Default Agent'
	AND P.[Key] IN (
		'view-mytemplates-option'
		,'view-company-template'
		,'view-xcelerate-library-template'
		,'view-branding'
		,'view-city-realty-template'
		)
GO
