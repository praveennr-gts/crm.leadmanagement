IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'edit-pocket-listings'
		)
BEGIN
	INSERT INTO Permissions (
		[PermissionName]
		,[Key]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'Edit Pocket Listings'
		,'edit-pocket-listings'
		,'Listings'
		,0
END
GO

DECLARE @MasterAdminIdRole INT
	,@DefaultAgentIdRole INT
	,@PocketPermission INT

SET @MasterAdminIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 756
			AND Rolename = 'Master Admin'
		)
SET @DefaultAgentIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 756
			AND Rolename = 'Default Agent'
		)
SET @PocketPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [key] = 'edit-pocket-listings'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @MasterAdminIdRole
			AND IdPermission = @PocketPermission
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @MasterAdminIdRole
		,@PocketPermission
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @DefaultAgentIdRole
			AND IdPermission = @PocketPermission
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @DefaultAgentIdRole
		,@PocketPermission
END