IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-showing-instructions')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-showing-instructions', 'View Showing Instructions', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-showing-instructions') FROM ROLES WHERE ROLENAME IN ('Master Admin', 'PMP – Designer','Default Agent'))
END

IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'edit-showing-instructions')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('edit-showing-instructions', 'Edit Showing Instructions', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-showing-instructions') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
END

