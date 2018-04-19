IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [KEY] = 'delete-email-listing-template')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('delete-email-listing-template', 'Delete Email Listing Template', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Default Agent'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-email-listing-template'))

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-email-listing-template'))
END

