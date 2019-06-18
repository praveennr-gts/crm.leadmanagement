UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDripMarketing', 'true')
WHERE IdAccountGroup = 526
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'view-listing-alert'
		,'view-mass-email-details'
		,'view-workflows'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Master Admin'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
GO
