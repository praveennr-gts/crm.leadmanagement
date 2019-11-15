INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN (
		'manage-users'
		,'login-as-user'
		)
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName = 'City Realty Manager'
	AND RP.IdRole IS NULL
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'benchmarking-routing'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Clearing Center Manager'
	AND RP.IdRole IS NULL
GO

