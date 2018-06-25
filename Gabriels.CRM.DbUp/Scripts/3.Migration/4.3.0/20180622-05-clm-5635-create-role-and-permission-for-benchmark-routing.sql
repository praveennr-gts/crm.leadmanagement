DECLARE	@roleName NVARCHAR(50) = 'Benchmark Routing',
		@idWebsite INT = 526,
		@permissionName NVARCHAR(50) = 'Benchmark Routing',
		@permissionKey NVARCHAR(50) = 'benchmarking-routing',
		@permissionCategory NVARCHAR(50) = 'Leads'

-- create permissions
IF(NOT EXISTS(SELECT 1 FROM [Permissions] WHERE [Key] = @permissionKey))
BEGIN
	INSERT INTO [Permissions] (PermissionName, [Key], Category)
		VALUES (@permissionName, @permissionKey, @permissionCategory)
END

DECLARE @permissionId INT
SELECT @permissionId = IdPermission FROM [Permissions] WHERE [Key] = @permissionKey

-- create role
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @roleName AND IdWebsite = @idWebsite))
BEGIN 
	INSERT INTO Roles (RoleName, IdWebsite)
		VALUES(@roleName, @idWebsite)
END

DECLARE @roleId INT
SELECT @roleId = IdRole FROM [Roles] WHERE [RoleName] = @roleName

-- associate permission to role
IF(NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = @roleId AND IdPermission = @permissionId))
BEGIN 
	INSERT INTO RolePermissions (IdRole, IdPermission)
		VALUES(@roleId, @permissionId)
END

