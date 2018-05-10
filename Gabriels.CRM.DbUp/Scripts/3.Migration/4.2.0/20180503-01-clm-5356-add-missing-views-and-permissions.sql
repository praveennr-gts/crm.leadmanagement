IF NOT EXISTS(SELECT 1 FROM Views WHERE Name = 'projectmanager-pmp')
BEGIN
	INSERT INTO Views(Name)
	VALUES('projectmanager-pmp')

	INSERT INTO ViewsPermissions(IdView, IdPermission)
	VALUES((SELECT IdView FROM Views WHERE Name = 'projectmanager-pmp'),(SELECT IdPermission FROM Permissions WHERE [Key]='pmp-task-admin'))

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='PMP – Designer'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-task-admin'))
END

