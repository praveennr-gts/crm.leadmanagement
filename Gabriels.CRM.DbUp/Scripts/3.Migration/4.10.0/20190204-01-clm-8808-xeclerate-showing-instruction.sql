IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
		WHERE R.RoleName = 'Default Agent'
			AND R.IdWebsite = 528
			AND P.[Key] = 'edit-showing-instructions'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.RoleName = 'Default Agent'
		AND R.IdWebsite = 528
		AND P.[Key] = 'edit-showing-instructions'
GO
