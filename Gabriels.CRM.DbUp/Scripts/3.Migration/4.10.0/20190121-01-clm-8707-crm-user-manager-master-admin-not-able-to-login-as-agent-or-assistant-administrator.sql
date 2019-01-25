IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.RoleName = 'Master Admin'
			AND R.IdWebsite = 0
			AND P.[Key] = 'add-lead-record-association'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND R.IdWebsite = 0
		AND P.[Key] = 'add-lead-record-association'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.RoleName = 'Master Admin'
			AND R.IdWebsite = 0
			AND P.[Key] = 'remove-tags'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND R.IdWebsite = 0
		AND P.[Key] = 'remove-tags'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.RoleName = 'Master Admin'
			AND R.IdWebsite = 0
			AND P.[Key] = 'manage-account-level-pocket-listing'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Master Admin'
		AND R.IdWebsite = 0
		AND P.[Key] = 'manage-account-level-pocket-listing'
GO

