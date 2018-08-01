IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'send-eblast-behalf-multiple-agents')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('send-eblast-behalf-multiple-agents', 'Send Eblast Behalf Multiple Agents', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-eblast-behalf-multiple-agents') FROM ROLES WHERE ROLENAME IN ('Master Admin'))

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-eblast-behalf-multiple-agents') FROM ROLES WHERE ROLENAME IN ('PMP – Designer'))
END