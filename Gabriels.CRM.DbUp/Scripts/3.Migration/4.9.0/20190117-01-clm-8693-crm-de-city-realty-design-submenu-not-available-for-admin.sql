IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'Master Admin'
			AND P.[Key] = 'view-city-realty-template'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND P.[Key] = 'view-city-realty-template'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'Master Admin'
			AND P.[Key] = 'view-city-realty-folder'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND P.[Key] = 'view-city-realty-folder'
	WHERE R.IdWebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'Master Admin'
			AND P.[Key] = 'view-clearing-center-folder'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND P.[Key] = 'view-clearing-center-folder'
	WHERE R.IdWebsite = 526
GO
