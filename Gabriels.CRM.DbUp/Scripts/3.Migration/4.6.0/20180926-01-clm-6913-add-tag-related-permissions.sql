IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'manage-company-tag')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('manage-company-tag', 'Manage Company Tags', 'Contacts')

	DECLARE @IDPERMISSION INT 
	SELECT @IDPERMISSION =  IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'manage-company-tag'
	
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	SELECT IDROLE, @IDPERMISSION AS IDPERMISSION FROM ROLES WHERE ROLENAME ='Admin - General Manager'

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	SELECT IDROLE, @IDPERMISSION AS IDPERMISSION FROM ROLES WHERE ROLENAME ='Master Admin'
END
GO
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-tag-creator-info')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-tag-creator-info', 'View user name that created tag', 'Contacts')

	DECLARE @IDPERMISSION INT 
	SELECT @IDPERMISSION =  IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-tag-creator-info'
	
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	SELECT IDROLE, @IDPERMISSION AS IDPERMISSION FROM ROLES WHERE ROLENAME ='Master Admin'
END