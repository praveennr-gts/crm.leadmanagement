INSERT INTO AOD_Assistants(IdAppUser)
	SELECT IdAppUser FROM AppUser
	WHERE IdPermissionGroup = (SELECT IdPermissionGroup FROM PermissionGroup WHERE GroupName = 'AOD Assistant')