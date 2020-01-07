DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'view-mass-email-details'
		,'view-deal'
		,'view-mytemplates-option'
		,'view-company-template'
		,'view-listing-marketing'
		,'view-xcelerate-library-template'
		,'view-branding'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 616
GO