DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN(
'View-Company-Template',
'View-Xcelerate-Library-Template',
'View-Branding',
'View-City-Realty-Template')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526 AND R.RoleName='Default Agent'
GO