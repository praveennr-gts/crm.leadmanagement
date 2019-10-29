INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'set-cross-marketing-templates'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 170
	AND R.RoleName = 'Master Admin'
GO
