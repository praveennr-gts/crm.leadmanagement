IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'add-templates'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Add Templates'
		,'add-templates'
		,'Templates'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'edit-templates'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Edit Templates'
		,'edit-templates'
		,'Templates'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'clone-templates'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'Clone Templates'
		,'clone-templates'
		,'Templates'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'add-templates'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT RP.IdRole
		,(
			SELECT IdPermission
			FROM Permissions
			WHERE [key] = 'add-templates'
			)
	FROM RolePermissions RP
	INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
	WHERE P.[Key] = 'add-edit-templates'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'edit-templates'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT RP.IdRole
		,(
			SELECT IdPermission
			FROM Permissions
			WHERE [key] = 'edit-templates'
			)
	FROM RolePermissions RP
	INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
	WHERE P.[Key] = 'add-edit-templates'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'clone-templates'
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT RP.IdRole
		,(
			SELECT IdPermission
			FROM Permissions
			WHERE [key] = 'clone-templates'
			)
	FROM RolePermissions RP
	INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
	WHERE P.[Key] = 'add-edit-templates'
END
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
WHERE P.[Key] = 'add-edit-templates'
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
INNER JOIN roles R ON RP.IdRole = R.IdRole
WHERE P.[Key] IN (
		'add-templates'
		,'edit-templates'
		)
	AND R.IdWebsite = 279
	AND R.RoleName = 'TTR - Agent'
GO

DELETE Permissions
WHERE [Key] = 'add-edit-templates'