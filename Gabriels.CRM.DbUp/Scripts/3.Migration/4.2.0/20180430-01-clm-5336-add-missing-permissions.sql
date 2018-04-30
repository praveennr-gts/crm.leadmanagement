IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-property-website-credentials')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-property-website-credentials', 'View Property Website Credentials', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-property-website-credentials') FROM ROLES WHERE ROLENAME IN ('Master Admin', 'Marketing Manager','Default Agent'))
END