
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [KEY] = 'add-edit-contact-group')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('add-edit-contact-group', 'Add Edit Contact Group', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-contact-group'))
END

------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [KEY] = 'floor-duty')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('floor-duty', 'Floor Duty', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Default Agent'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'floor-duty'))

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'floor-duty'))
END
------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [KEY] = 'remove-tags')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('remove-tags', 'Remove Tags', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Default Agent'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'remove-tags'))

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Master Admin'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'remove-tags'))
END
------------------------------------------------------------------------
