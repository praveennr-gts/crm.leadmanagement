	IF NOT EXISTS(SELECT Top 1 1 FROM Permissions WHERE [Key] = 'copy-workflow')
	Begin

	INSERT INTO Permissions([Key], PermissionName, Category, IsRoleSpecific)
	Select 'copy-workflow','Copy Workflow','Campaigns',0

	Insert Into RolePermissions(IdRole,IdPermission)
	Select IdRole,(Select IdPermission FROM Permissions WHERE [Key] = 'copy-workflow')
	From RolePermissions a
	Inner Join Permissions b
	On a.IdPermission = b.IdPermission
	Where [Key]='add-workflow'

	UNION

	Select IdRole,(Select IdPermission FROM Permissions WHERE [Key] = 'copy-workflow')
	FROM Roles
	WHERE IdWebsite = 526 AND RoleName='Default Agent'
	   	 
	End
