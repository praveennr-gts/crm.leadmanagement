
--CREATE NEW ROLE 'PMP – Agent' FOR AFH
DECLARE	@role NVARCHAR(50) = 'PMP – Agent',
@idwebsite INT = 258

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
DECLARE @IDEWEBSITE INT = 258
DECLARE @PERMISSION NVARCHAR(25) = 'view-listing-expenses'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Agent' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Agent' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END