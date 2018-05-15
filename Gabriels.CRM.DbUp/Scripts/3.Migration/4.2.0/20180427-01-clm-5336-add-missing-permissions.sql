IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listing-report')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listing-report', 'View Listing Report', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-report') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END

IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listing-notes')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listing-notes', 'View Listing Notes', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-notes') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END

IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listing-impressions')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listing-impressions', 'View Listing Impressions', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-impressions') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END

IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-listing-expenses')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-listing-expenses', 'View Listing Expenses', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-expenses') FROM ROLES WHERE ROLENAME IN ('Master Admin','Default Agent'))
END

