INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'edit-showing-instructions'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Default Agent'
	AND RP.IdRole IS NULL
GO
