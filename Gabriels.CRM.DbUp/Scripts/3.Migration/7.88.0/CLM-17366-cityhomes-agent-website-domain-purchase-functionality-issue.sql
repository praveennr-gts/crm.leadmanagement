DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('manageagentwebsite')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 680
	AND RP.IdRole IS NOT NULL
GO

DELETE Permissions
WHERE [Key] = 'manageagentwebsite'
GO

UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableAgentWebsiteManagement', 'true')
WHERE IdAccountGroup = 680
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('website-design-studio')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 680
	AND RP.IdRole IS NULL
GO