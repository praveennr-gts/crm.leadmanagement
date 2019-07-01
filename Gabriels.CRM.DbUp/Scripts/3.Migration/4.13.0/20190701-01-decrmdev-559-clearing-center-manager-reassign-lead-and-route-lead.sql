IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'reassign-lead'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT a.IdRole
		,b.IdPermission
	FROM Roles a
	INNER JOIN Permissions b ON a.RoleName = 'Clearing Center Manager'
		AND b.[Key] = 'reassign-lead'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'route-lead'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT a.IdRole
		,b.IdPermission
	FROM Roles a
	INNER JOIN Permissions b ON a.RoleName = 'Clearing Center Manager'
		AND b.[Key] = 'route-lead'
END