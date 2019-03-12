UPDATE Roles
SET RoleName = 'TTR - Agent'
WHERE IdWebsite = 279
	AND RoleName = 'Default Agent'
GO

UPDATE AppUser_Contexts
SET [Name] = 'TTR - Agent'
WHERE IdAccountGroup = 279
	AND [Name] = 'Default Agent'
GO

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN Permissions P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 279
	AND R.RoleName = 'TTR - Agent'
	AND P.[Key] = 'assign-contact-group'
GO
