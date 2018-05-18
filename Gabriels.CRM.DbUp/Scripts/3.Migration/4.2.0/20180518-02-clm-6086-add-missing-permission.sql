--PERMISSIONS AND CREATE ROLE BASED ON EXISTING ONE AND ASSOCIATE WITH USERS
DECLARE	@role NVARCHAR(50) = 'PMP – Designer',
@newRole NVARCHAR(50) = 'PMP – Designer - 258',
@idwebsite INT = 258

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

IF (EXISTS(SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer - 258') AND
NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer - 258') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-property-website')))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer - 258'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-property-website'))
END