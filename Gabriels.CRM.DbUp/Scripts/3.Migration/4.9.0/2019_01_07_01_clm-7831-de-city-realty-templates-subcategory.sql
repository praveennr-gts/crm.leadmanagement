IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [Key] = 'view-city-realty-template'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-city-realty-template'
		,'View City Realty Template'
		,'Templates'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Consultant'
			AND P.[Key] = 'view-city-realty-template'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'City Realty Consultant'
		AND P.[Key] = 'view-city-realty-template'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Manager'
			AND P.[Key] = 'view-city-realty-template'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'City Realty Manager'
		AND P.[Key] = 'view-city-realty-template'
GO
