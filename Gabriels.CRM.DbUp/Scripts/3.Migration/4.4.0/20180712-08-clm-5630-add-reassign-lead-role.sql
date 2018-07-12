DECLARE	@roleName NVARCHAR(50) = 'Reassign Lead',
		@idWebsite INT = 526,
		@permissionKey NVARCHAR(50) = 'reassign-lead'
		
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