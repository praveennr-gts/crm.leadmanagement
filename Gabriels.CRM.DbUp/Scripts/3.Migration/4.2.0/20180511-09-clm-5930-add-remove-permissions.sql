DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Assistant Administrator')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-pocket-listing')

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME ='Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Assistant Administrator'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
END