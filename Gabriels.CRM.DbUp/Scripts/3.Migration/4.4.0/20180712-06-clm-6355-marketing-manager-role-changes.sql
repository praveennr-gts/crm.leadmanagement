--REMOVE FROM 'Marketing Manager' THE PERMISSIONS:  'view-lead', 'view-contact'
DECLARE @idwebsite INT = 0
DECLARE @role NVARCHAR(50) = 'Marketing Manager',
		@permission NVARCHAR(50) = 'view-lead';
		
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = @permission)
	
	
SET @permission = 'view-contact';
		
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = @permission)
GO

--CREATE NEW ROLE 'Marketing Manager' FOR AFH
DECLARE	@role NVARCHAR(50) = 'Marketing Manager',
@idwebsite INT = 288

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite))
BEGIN 
	INSERT INTO Roles(RoleName, IdWebsite)
	VALUES(@role, @idwebsite)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)
	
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

--ADD 'view-lead' TO AFH 'Marketing Manager'
DECLARE @IDEWEBSITE INT = 288
DECLARE @PERMISSION NVARCHAR(25) = 'view-lead'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO

--ADD 'view-contact' TO AFH 'Marketing Manager'
DECLARE @IDEWEBSITE INT = 288
DECLARE @PERMISSION NVARCHAR(25) = 'view-contact'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO
