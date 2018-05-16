
DECLARE	@role NVARCHAR(50) = 'Default Agent',
@newRole NVARCHAR(50) = 'Default Agent - 526',
@idwebsite INT = 526

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Default Agent - 526') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-approval'))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Default Agent - 526'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-approval'))
END

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Default Agent - 526') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pmp-task'))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Default Agent - 526'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pmp-task'))
END

DELETE FROM ViewsPermissions WHERE IdView  = (SELECT IdView FROM Views WHERE Name = 'projectdetail')

IF NOT EXISTS(SELECT 1 FROM ViewsPermissions WHERE IdView = (SELECT IdView FROM Views WHERE Name = 'projectdetail')
											AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key]='view-pmp-task'))
BEGIN
	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectdetail'),(SELECT IdPermission FROM Permissions WHERE [Key]='view-pmp-task'))
END