DECLARE @IdPermission INT
	,@IdRole INT
GO

IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [Key] = 'view-city-realty-template'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-city-realty-template'
		,'View City Realty Template'
		,'Templates'
GO

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-city-realty-template'
GO

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'City Realty Consultant'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = @IdRole
			AND IdPermission = @IdPermission
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT @IdPermission
		,@IdRole
GO

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'City Realty Manager'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = @IdRole
			AND IdPermission = @IdPermission
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT @IdPermission
		,@IdRole
GO