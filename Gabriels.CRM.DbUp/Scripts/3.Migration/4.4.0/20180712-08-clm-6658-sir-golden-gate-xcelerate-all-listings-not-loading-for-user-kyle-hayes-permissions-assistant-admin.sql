DECLARE @PERMISSION NVARCHAR(25) = 'view-listings'
DECLARE @IDPERMISSION INT

SELECT @IDPERMISSION = IDPERMISSION FROM [PERMISSIONS] WHERE [KEY] = @PERMISSION

--delete from all Assistant Administrators
DELETE FROM RolePermissions
	WHERE 
	IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = @PERMISSION ) 
	AND 
	IdRole in (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator' )

--add to all Assistan Administrator
INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	SELECT IDROLE, @IDPERMISSION AS IDPERMISSION 
	FROM ROLES
	WHERE RoleName='Assistant Administrator' 