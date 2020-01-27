DECLARE @Roles TABLE (IdRole INT)

INSERT INTO @Roles
SELECT DISTINCT RP.IdRole
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
WHERE IdWebsite IN (
		170
		,600
		,607
		)

INSERT INTO RolePermissions (
	IdROle
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM @Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'benchmarking-routing'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND R.IdRole = RP.IdRole
WHERE RP.IdRole IS NULL
GO
