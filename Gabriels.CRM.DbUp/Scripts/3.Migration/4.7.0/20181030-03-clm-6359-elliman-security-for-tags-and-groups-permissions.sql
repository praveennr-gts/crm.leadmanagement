--CREATE NEW ROLE 'MASTER ADMIN' FOR DE
DECLARE	@role NVARCHAR(50) = 'Master Admin',
@idwebsite INT = 526
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite))
BEGIN 
	INSERT INTO Roles(RoleName, IdWebsite)
	VALUES(@role, @idwebsite)

--COPY Permissions from default 'Master Admin'
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)

--UPDATE EXISTING USERS THAT have default Master Admin Role to a new ROLE created for 526
    UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)
END

GO

--INSERT New Permissions

IF(NOT EXISTS(SELECT 1 FROM Permissions WHERE [key] = 'disassociate-restricted-tag' ))
BEGIN
    INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('disassociate-restricted-tag', 'Disassociate Restricted Tag From Contact', 'Contact') 
END	
GO

IF(NOT EXISTS(SELECT 1 FROM Permissions WHERE [key] ='disassociate-restricted-contact-group' ))
BEGIN
    INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('disassociate-restricted-contact-group', 'Disassociate Restricted Contact Group From Contact', 'Contact') 
END	
GO

IF(NOT EXISTS(SELECT 1 FROM Permissions WHERE [key] = 'manage-restricted-tag' ))
BEGIN
    INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('manage-restricted-tag', 'Manage Restricted Tag', 'Tags') 
END	
GO

IF(NOT EXISTS(SELECT 1 FROM Permissions WHERE [key] = 'manage-restricted-contact-group' ))
BEGIN
    INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('manage-restricted-contact-group', 'Manage Restricted Contact Group', 'Contacts') 
END	
GO


-- ADD NEW PERMISSIONS TO MASTER ADMIN - 526

DECLARE @IDWEBSITE INT = 526
DECLARE @PERMISSION NVARCHAR(50) = 'disassociate-restricted-tag'

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO

DECLARE @IDWEBSITE INT = 526
DECLARE @PERMISSION NVARCHAR(50) = 'disassociate-restricted-contact-group'

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO

DECLARE @IDWEBSITE INT = 526
DECLARE @PERMISSION NVARCHAR(50) = 'manage-restricted-tag'

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO

DECLARE @IDWEBSITE INT = 526
DECLARE @PERMISSION NVARCHAR(50) = 'manage-restricted-contact-group'

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Master Admin' AND IdWebsite = @IDWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END
