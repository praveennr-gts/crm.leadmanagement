IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'delete-project-submission')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('delete-project-submission', 'Delete Project Submission', 'Projects')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-project-submission'))
END