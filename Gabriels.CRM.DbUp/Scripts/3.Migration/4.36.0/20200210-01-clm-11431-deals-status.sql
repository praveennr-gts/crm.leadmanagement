INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'edit-commission'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Default Agent'
	AND RP.IdRole IS NULL
GO
