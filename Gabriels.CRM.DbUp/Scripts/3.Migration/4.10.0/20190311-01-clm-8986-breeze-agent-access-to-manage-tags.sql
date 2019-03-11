INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'remove-tags'
LEFT JOIN RolePermissions RP ON P.IdPermission = RP.IdPermission
	AND R.IdRole = RP.IdRole
WHERE R.RoleName = 'PMP – Agent'
	AND R.IdWebsite = 258
	AND RP.IdRole IS NULL