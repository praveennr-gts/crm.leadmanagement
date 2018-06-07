IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-reports-all-agents-admin')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-reports-all-agents-admin', 'View Reports All Agents Admin', 'Business Reports')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports-all-agents-admin') FROM ROLES WHERE ROLENAME IN ('Master Admin','Admin - General Manager'))
END
