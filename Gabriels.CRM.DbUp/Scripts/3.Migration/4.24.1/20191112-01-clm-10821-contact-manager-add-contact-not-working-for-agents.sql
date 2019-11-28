INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'view-teams'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.RoleName LIKE '%Agent%'
	AND RP.IdRole IS NULL
GO
