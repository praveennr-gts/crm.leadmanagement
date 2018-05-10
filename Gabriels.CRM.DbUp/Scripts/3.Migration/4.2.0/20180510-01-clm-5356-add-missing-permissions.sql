IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-property-website')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-property-website', 'View Property Website', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-property-website') FROM ROLES WHERE ROLENAME IN ('Default Agent'))
END

