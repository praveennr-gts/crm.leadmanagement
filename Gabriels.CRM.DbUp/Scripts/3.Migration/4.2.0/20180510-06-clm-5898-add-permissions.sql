IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-all-pmp-task-admin')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-all-pmp-task-admin', 'View All Pmp Task Admin', 'Projects')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-all-pmp-task-admin'))
END