

	INSERT INTO dbo.[RolePermissions] (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,P.IdPermission
	FROM dbo.Roles R
	INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-print-order'
	LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
		AND P.IdPermission = RP.IdPermission
	WHERE R.IdWebsite = 170
		AND R.RoleName = 'Master Admin'
		AND RP.IdRole IS NULL

GO
