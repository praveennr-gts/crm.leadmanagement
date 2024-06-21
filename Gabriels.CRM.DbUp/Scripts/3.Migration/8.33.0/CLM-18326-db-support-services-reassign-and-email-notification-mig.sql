IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE PermissionName = 'Support Service Reassign Request'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		,IsRoleSpecific
		)
	SELECT 'Support Service Reassign Request'
		,'support-service-reassign-request'
		,'Support Service'
		,0
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN ('support-service-reassign-request')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 493
	AND R.RoleName = 'Master Admin'
	AND RP.IdRole IS NULL
GO

