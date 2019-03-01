DECLARE @IdAdminRole INT
	,@IdDesignerRole INT

SET @IdAdminRole = (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 258
		)
SET @IdDesignerRole = (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'PMP – Designer'
			AND IdWebsite = 258
		)

SELECT IdPermission
INTO #AdminPermission
FROM RolePermissions
WHERE IdRole = @IdAdminRole

SELECT IdPermission
INTO #DesignerPermission
FROM RolePermissions
WHERE IdRole = @IdDesignerRole

SELECT a.IdPermission
INTO #NewPermission
FROM #DesignerPermission a
LEFT JOIN #AdminPermission b ON a.IdPermission = b.IdPermission
WHERE b.IdPermission IS NULL

IF NOT EXISTS (
		SELECT *
		FROM RolePermissions
		WHERE IdRole = @IdAdminRole
			AND IdPermission IN (
				SELECT IdPermission
				FROM #NewPermission
				)
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdAdminRole
		,IdPermission
	FROM #NewPermission
END