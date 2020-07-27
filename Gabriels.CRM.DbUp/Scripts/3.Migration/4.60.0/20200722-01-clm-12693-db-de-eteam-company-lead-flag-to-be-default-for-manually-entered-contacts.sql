IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'set-company-lead-flag'
		)
	INSERT INTO [Permissions] (
		PermissionName
		,[Key]
		,Category
		,IsRoleSpecific
		)
	SELECT 'Set Company Lead Flag'
		,'set-company-lead-flag'
		,'Contacts'
		,1

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'set-company-lead-flag'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Manager'
		,'City Realty Consultant'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
	AND RP.IdPermission IS NULL
GO