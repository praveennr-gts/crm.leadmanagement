IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-all-notes')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-all-notes', 'View All Notes', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-all-notes') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
END
