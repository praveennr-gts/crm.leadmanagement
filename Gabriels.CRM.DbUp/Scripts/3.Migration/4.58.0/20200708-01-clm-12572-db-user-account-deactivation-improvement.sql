IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [key] LIKE '%deactivate-users%'
		)
BEGIN
	INSERT INTO [Permissions] (
		[key]
		,[PermissionName]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'deactivate-users'
		,'Deactivate Users'
		,'Settings Users'
		,0
END
GO

DECLARE @IdPermission INT

SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [key] LIKE '%deactivate-users%'
		);

WITH CTE
AS (
	SELECT DISTINCT IdRole
	FROM RolePermissions
	WHERE IdRole IN (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
			)
		AND IdPermission <> @IdPermission
	)
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT IdRole
	,@IdPermission
FROM CTE