DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-followup-lead'

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM [Roles] R
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND @IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 526
	AND R.RoleName IN (
		'Clearing Center Consultant'
		,'Clearing Center Manager'
		)
GO