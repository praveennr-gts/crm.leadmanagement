DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'send-email-quick-message'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDripMarketing', 'false')
WHERE IdAccountGroup = 526
GO

DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'add-edit-workflow'
		,'delete-workflow'
		,'view-workflows'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
GO



