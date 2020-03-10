IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'view-property-website-credentials'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-property-website-credentials'
		,'View Property Website Credentials'
		,'Listings'
		,1

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'view-property-website-credentials'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdWebsite NOT IN(526,561)
AND RP.IdRole IS NULL
