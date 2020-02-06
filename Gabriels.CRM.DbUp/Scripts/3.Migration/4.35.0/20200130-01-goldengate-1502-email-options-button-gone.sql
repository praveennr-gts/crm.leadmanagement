DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions] P
WHERE P.[Key] = 'view-template-settings-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT DISTINCT RP1.IdRole
	,@IdPermission
FROM RolePermissions RP1
INNER JOIN [Permissions] P ON P.[Key] IN (
		'add-edit-templates'
		,'edit-templates'
		)
	AND RP1.IdPermission = P.IdPermission
LEFT JOIN RolePermissions RP2 ON RP1.IdRole = RP2.IdRole
	AND RP2.IdPermission = @IdPermission
WHERE RP2.IdPermission IS NULL
GO
