IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'clear-cache')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('clear-cache', 'Clear Cache', 'Administration')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'clear-cache') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
END
