IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'delete-print-listing-template')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('delete-print-listing-template', 'Delete Print Listing Template', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-print-listing-template') FROM ROLES WHERE ROLENAME IN ('Default Agent', 'Master Admin'))
END