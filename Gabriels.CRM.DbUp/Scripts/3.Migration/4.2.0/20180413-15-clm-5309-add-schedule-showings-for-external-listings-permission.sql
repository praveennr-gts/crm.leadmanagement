--CREATE ROLE
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Schedule Showing')
	INSERT INTO Roles(RoleName)
	VALUES ('Schedule Showing')

--CREATE PERMISSION
IF NOT EXISTS (SELECT 1 FROM Permissions WHERE [Key] = 'schedule-showings-for-external-listings')
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('schedule-showings-for-external-listings', 'Schedule Showings For External Listings', 'Listings')

--CREATE ROLE PERMISSION
IF NOT EXISTS (SELECT 1 FROM RolePermissions WHERE IDROLE = (SELECT IDROLE FROM ROLES WHERE ROLENAME ='Schedule Showing')
											AND IDPERMISSION = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings-for-external-listings'))
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME ='Schedule Showing'), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings-for-external-listings'))

--ASOCIATE ROLE WITH TIMMS ASSOCIATES CLIENT 
IF NOT EXISTS (SELECT 1 FROM AppUser_Context_Roles WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Schedule Showing'))
	INSERT INTO AppUser_Context_Roles(IdAppUserContext,IdRole)
	SELECT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Schedule Showing') 
	FROM AppUser_Contexts WHERE IdAccountGroup = 10 AND IdAccount = 83411 AND Name = 'Default Agent'