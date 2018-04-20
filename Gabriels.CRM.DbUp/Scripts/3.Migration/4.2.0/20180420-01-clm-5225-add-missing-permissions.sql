IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'property-website')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('property-website', 'Property Website', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'property-website'))
END