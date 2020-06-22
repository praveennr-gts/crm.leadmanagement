UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSIRNetworkListings', 'true')
WHERE IdAccountGroup = 279
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-sir-network-listings'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 279
	AND RP.IdRole IS NULL
GO