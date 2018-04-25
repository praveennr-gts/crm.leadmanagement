IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'property-marketing')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('property-marketing', 'Property Marketing', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'property-marketing') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'download-lead')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('download-lead', 'Download Lead', 'Leads')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'download-lead') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'print-approval')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('print-approval', 'Print Approval', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'print-approval') FROM ROLES WHERE ROLENAME IN ('Master Admin'))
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
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'property-marketing')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('property-marketing', 'Property Marketing', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'property-marketing') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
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
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-users')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-users', 'View Users', 'Projects')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-users') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END
IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'agent-contact-group')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('agent-contact-group', 'Agent Contact Group', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'agent-contact-group') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END