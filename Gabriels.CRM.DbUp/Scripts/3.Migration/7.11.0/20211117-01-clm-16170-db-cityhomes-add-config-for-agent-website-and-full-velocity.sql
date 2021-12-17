IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'managefullvelocitycrm'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'ManageFullVelocityCRM'
		,'managefullvelocitycrm'
		,'Settings Users'
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'managefullvelocitycrm'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 680
	AND RP.IdRole IS NULL
GO
