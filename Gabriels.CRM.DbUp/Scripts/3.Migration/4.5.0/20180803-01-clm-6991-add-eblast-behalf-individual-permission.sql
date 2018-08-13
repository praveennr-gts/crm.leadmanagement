IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'send-eblast-behalf-single-agent')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('send-eblast-behalf-single-agent', 'Send Eblast Behalf Single Agent', 'Contacts')

	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-eblast-behalf-single-agent') FROM ROLES WHERE ROLENAME IN ('PMP – Designer'))

	DELETE FROM dbo.RolePermissions
	WHERE IDPERMISSION  = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-eblast-behalf-multiple-agents')
		AND IDROLE IN (SELECT IDROLE FROM ROLES WHERE ROLENAME IN ('PMP – Designer'))
END