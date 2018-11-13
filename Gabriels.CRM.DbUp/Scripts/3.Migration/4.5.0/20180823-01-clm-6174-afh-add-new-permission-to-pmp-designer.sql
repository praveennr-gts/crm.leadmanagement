IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'property-website-with-accepted-pmp')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('property-website-with-accepted-pmp', 'Property Website With Accepted PMP', 'Listings')
END

DECLARE @IDEWEBSITE INT = 258
DECLARE @PERMISSION NVARCHAR(50) = 'property-website-with-accepted-pmp'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'PMP – Designer' AND IdWebsite = @IDEWEBSITE)
	AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'property-website')
