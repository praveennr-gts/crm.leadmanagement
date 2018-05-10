IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'add-listing-notes')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('add-listing-notes', 'Add Listing Notes', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-listing-notes') FROM ROLES WHERE ROLENAME IN ('Master Admin', 'PMP – Agent'))
END