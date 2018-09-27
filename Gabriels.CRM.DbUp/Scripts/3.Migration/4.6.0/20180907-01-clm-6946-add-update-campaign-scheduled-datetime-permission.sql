IF NOT EXISTS(SELECT 1 FROM Permissions WHERE [Key] = 'update-campaign-scheduled-datetime')
BEGIN
	INSERT INTO Permissions([Key], PermissionName, Category)
	VALUES('update-campaign-scheduled-datetime', 'Update Campaign Scheduled Datetime', 'Campaigns')
	
	
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	(SELECT IDROLE, (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'update-campaign-scheduled-datetime') 
	FROM ROLES WHERE ROLENAME IN ('Admin - General Manager',
									'AOD - Assistant',
									'AQ – Approval person',
									'Assistant Administrator',
									'Benchmark Routing',
									'Default Agent',
									'Lead Manager',
									'Marketing Manager',
									'Master Admin',
									'PMP – Agent',
									'PMP – Designer'))
END