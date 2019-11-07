CREATE TABLE #tmp_DERegionIdwebsites (IdWebsite INT)

INSERT INTO #tmp_DERegionIdwebsites (IdWebsite)
VALUES (510)
	,(512)
	,(527)
	,(591)
	,(593)
	,(594)
	,(595)
	,(611)
	,(612)
GO

CREATE TABLE #tmp_CIRERegionIdwebsites (IdWebsite INT)

INSERT INTO #tmp_CIRERegionIdwebsites (IdWebsite)
VALUES (607)
	,(600)
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT B.RoleName
		,A.IdWebsite
	FROM #tmp_DERegionIdwebsites A
	INNER JOIN Roles B ON B.IdWebsite = 526
	LEFT JOIN Roles C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT B.RoleName
		,A.IdWebsite
	FROM #tmp_CIRERegionIdwebsites A
	INNER JOIN Roles B ON B.IdWebsite = 170
	LEFT JOIN Roles C ON A.IdWebsite = C.IdWebsite
	WHERE C.IdWebsite IS NULL
END
GO

CREATE TABLE #tmp_DERolePermissions (
	IdPermission INT
	,RoleName VARCHAR(200)
	)

INSERT INTO #tmp_DERolePermissions (
	IdPermission
	,RoleName
	)
SELECT B.IdPermission
	,A.RoleName
FROM Roles A
INNER JOIN RolePermissions B ON A.IdRole = B.IdRole
WHERE A.IdWebsite = 526
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT B.IdRole
	,C.IdPermission
FROM #tmp_DERegionIdwebsites A
INNER JOIN Roles B ON A.IdWebsite = B.IdWebsite
INNER JOIN #tmp_DERolePermissions C ON B.RoleName = C.RoleName
LEFT JOIN RolePermissions D ON D.IdRole = B.IdRole
	AND D.IdPermission = C.IdPermission
WHERE D.IdRole IS NULL
GO

CREATE TABLE #tmp_CIRERolePermissions (
	IdPermission INT
	,RoleName VARCHAR(200)
	)

INSERT INTO #tmp_CIRERolePermissions (
	IdPermission
	,RoleName
	)
SELECT B.IdPermission
	,A.RoleName
FROM Roles A
INNER JOIN RolePermissions B ON A.IdRole = B.IdRole
WHERE A.IdWebsite = 170
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT B.IdRole
	,C.IdPermission
FROM #tmp_CIRERegionIdwebsites A
INNER JOIN Roles B ON A.IdWebsite = B.IdWebsite
INNER JOIN #tmp_CIRERolePermissions C ON B.RoleName = C.RoleName
LEFT JOIN RolePermissions D ON D.IdRole = B.IdRole
	AND D.IdPermission = C.IdPermission
WHERE D.IdRole IS NULL
GO

