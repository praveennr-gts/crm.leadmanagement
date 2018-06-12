IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-reports-all-agents')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-reports-all-agents', 'View Reports All Agents', 'Business Reports')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports-all-agents') FROM ROLES WHERE ROLENAME IN ('Master Admin','Admin - General Manager'))
END
