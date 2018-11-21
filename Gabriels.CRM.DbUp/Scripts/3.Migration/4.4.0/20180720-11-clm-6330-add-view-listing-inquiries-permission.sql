IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listing-inquiries')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listing-inquiries', 'View Listing Inquiries', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-inquiries') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
END