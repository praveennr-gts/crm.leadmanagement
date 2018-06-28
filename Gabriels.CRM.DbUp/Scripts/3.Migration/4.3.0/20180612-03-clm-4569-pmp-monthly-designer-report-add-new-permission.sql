IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-reports-all-designers')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-reports-all-designers', 'View Reports All Designers', 'Business Reports')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports-all-designers') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
END
