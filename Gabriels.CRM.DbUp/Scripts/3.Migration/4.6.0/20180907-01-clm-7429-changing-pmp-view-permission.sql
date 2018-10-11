UPDATE ViewsPermissions
	SET IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = 'view-pmp-task')
WHERE IdView = (SELECT IdView FROM Views WHERE name = 'projectmanager-pmp')