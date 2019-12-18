IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 552
			AND RoleName IN (
				'Master Admin'
				,'Default Agent'
				)
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT RoleName
		,552
	FROM Roles
	WHERE IdWebsite = 0
		AND RoleName IN (
			'Master Admin'
			,'Default Agent'
			)
END
GO

CREATE TABLE #tmp_RolePermissions (
	IdPermission INT
	,RoleName VARCHAR(200)
	)

INSERT INTO #tmp_RolePermissions (
	IdPermission
	,RoleName
	)
SELECT B.IdPermission
	,A.RoleName
FROM Roles A
INNER JOIN RolePermissions B ON A.IdRole = B.IdRole
WHERE A.IdWebsite = 0
	AND A.RoleName IN (
		'Master Admin'
		,'Default Agent'
		)
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT B.IdRole
	,C.IdPermission
FROM Roles B
INNER JOIN #tmp_RolePermissions C ON B.RoleName = C.RoleName
	AND B.IdWebsite = 552
LEFT JOIN RolePermissions D ON D.IdRole = B.IdRole
	AND D.IdPermission = C.IdPermission
WHERE D.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'add-edit-service-provider'
		,'view-service-provider'
		,'delete-service-provider'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 552
	AND RP.IdRole IS NULL
GO

UPDATE C
SET C.idrole = E.IdRole
FROM Appuser A
INNER JOIN AppUser_Contexts B ON A.IdAppUser = B.IdAppUser
INNER JOIN AppUser_Context_Roles C ON B.IdAppUserContext = C.IdAppUserContext
INNER JOIN Roles D ON C.IdRole = D.IdRole
LEFT JOIN Roles E ON E.IdWebsite = 552
	AND D.RoleName = E.RoleName
WHERE A.IdAccountGroup = 552
GO