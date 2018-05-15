DELETE FROM AppUser_Context_Roles
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Schedule Showing') 

DELETE FROM RolePermissions WHERE IDROLE = (SELECT IDROLE FROM ROLES WHERE ROLENAME ='Schedule Showing')
											AND IDPERMISSION = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings-for-external-listings')
DELETE FROM Permissions WHERE [Key] = 'schedule-showings-for-external-listings'

DELETE FROM Roles WHERE RoleName = 'Schedule Showing'

--PERMISSIONS AND CREATE ROLE BASED ON EXISTING ONE AND ASSOCIATE WITH USERS
DECLARE	@role NVARCHAR(50) = 'Default Agent',
@newRole NVARCHAR(50) = 'Default Agent - 570',
@idwebsite INT = 570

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

--ADD MISSING PERMISSION
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [Key] = 'schedule-showings-for-external-listings')
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('schedule-showings-for-external-listings', 'Schedule Showings For External Listings', 'Listings')

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME ='Default Agent') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings-for-external-listings'))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Default Agent'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings-for-external-listings'))
END

