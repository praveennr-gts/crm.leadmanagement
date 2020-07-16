DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-expired-listing'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND RP.IdRole IS NOT NULL
GO