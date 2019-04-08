IF (DB_NAME() = 'CRM_DEV')
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,M.IdPermission
	FROM Roles R
	INNER JOIN (
		SELECT IdPermission
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		WHERE R.RoleName != 'Master Admin'
			AND R.IdWebsite = 526
		
		EXCEPT
		
		SELECT IdPermission
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		WHERE R.RoleName = 'Master Admin'
			AND R.IdWebsite = 526
		) M ON 1 = 1
	WHERE R.RoleName = 'Master Admin'
		AND R.IdWebsite = 526
GO

