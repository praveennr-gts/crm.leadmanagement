IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'add-edit-tags'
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
		AND b.[Key] = 'add-edit-tags'
END