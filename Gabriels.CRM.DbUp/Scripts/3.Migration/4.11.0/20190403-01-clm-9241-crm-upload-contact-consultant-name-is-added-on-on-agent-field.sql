INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'manage-company-tag'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.RoleName IN (
		'Master Admin'
		,'Admin - General Manager'
		)
	AND R.IdWebsite = 526
	AND RP.IdRole IS NULL
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN (
		'upload-contact'
		,'download-contact'
		,'remove-tags'
		)
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
	AND R.IdWebsite = 526
	AND RP.IdRole IS NULL
GO
