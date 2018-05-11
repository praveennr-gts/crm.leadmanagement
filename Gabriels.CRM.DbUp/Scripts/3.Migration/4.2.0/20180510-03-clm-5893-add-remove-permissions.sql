IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'view-showings')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('view-showings', 'View Showings', 'Listings')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-showings') FROM ROLES WHERE ROLENAME IN ('Master Admin', 'Default Agent'))
END

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-print-order')