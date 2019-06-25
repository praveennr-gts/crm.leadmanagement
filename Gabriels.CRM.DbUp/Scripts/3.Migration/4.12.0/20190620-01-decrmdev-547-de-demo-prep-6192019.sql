INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'view-listings'
		,'add-edit-deal'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
	AND RP.IdRole IS NULL
GO
