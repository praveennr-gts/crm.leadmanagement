IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'add-edit-pmt-templates'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'add-edit-pmt-templates'
		,'Add Edit PMT Templates'
		,'Listings'
		,1

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'add-edit-pmt-templates'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE RP.IdRole IS NULL
