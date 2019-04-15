INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'add-edit-availability'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.RoleName = 'Master Admin'
	AND R.IdWebsite = 258
	AND RP.IdPermission IS NULL
GO