IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN Permissions P ON P.IdPermission = RP.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'Master Admin'
			AND P.[Key] = 'view-listing-inquiries'
		)
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM Roles R
	INNER JOIN Permissions P ON R.IdWebsite = 526
		AND R.RoleName = 'Master Admin'
		AND P.[Key] = 'view-listing-inquiries'
GO