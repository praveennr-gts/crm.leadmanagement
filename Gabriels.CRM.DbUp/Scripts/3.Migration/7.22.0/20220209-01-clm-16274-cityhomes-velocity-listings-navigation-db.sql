IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [key] = 'view-local-listings'
		)
BEGIN
	INSERT INTO [Permissions] (
		[Key]
		,[PermissionName]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'view-local-listings'
		,'View Local Listings'
		,'Listings'
		,0
END
GO

DECLARE @IdPermission INT
	,@IdRole INT

SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [key] = 'view-local-listings'
		)
SET @IdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 680
			AND RoleName = 'FullVelocitySubscriptionAgent'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions
		WHERE IdRole = @IdRole
			AND IdPermission = @IdPermission
		)
BEGIN
	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT @IdRole
		,@IdPermission
END