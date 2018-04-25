IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listings')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listings', 'View Listings', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listings') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'download-lead')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('download-lead', 'Download Lead', 'Leads')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'download-lead') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'add-edit-project')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('add-edit-project', 'Add Edit Project', 'Projects')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-project') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'property-domain')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('property-domain', 'Property Domain', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'property-domain') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'print-listing')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('print-listing', 'Print Listing', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'print-listing') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'add-edit-availability')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('add-edit-availability', 'Add Edit Availability', 'Calendar')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-availability') FROM ROLES WHERE ROLENAME IN ('Master Admin','AOD - Assistant'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'create-task-behalf-user')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('create-task-behalf-user', 'Create Task Behalf User', 'Projects')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'create-task-behalf-user') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-private-contact-groups')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-private-contact-groups', 'View Private Contact Groups', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-private-contact-groups') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END