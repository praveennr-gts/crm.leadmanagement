UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePresentationBuilder', 'true')
WHERE IdAccountGroup = 618
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-presentation-builder'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	VALUES (
		'View Presentation Builder'
		,'view-presentation-builder'
		,'Listing Presentation'
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-presentation-builder'
		)
BEGIN
INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-presentation-builder'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 618
	AND RP.IdRole IS NULL
END
GO
