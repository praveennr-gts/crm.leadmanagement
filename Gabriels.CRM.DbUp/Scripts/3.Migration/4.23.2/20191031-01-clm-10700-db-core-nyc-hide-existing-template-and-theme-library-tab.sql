IF NOT EXISTS(Select Top 1 1 FROM Permissions WHERE [Key]='send-email-quick-message')
Insert Into Permissions(PermissionName,[Key],Category,IsRoleSpecific)
Select 'Send Email Quick Message','send-email-quick-message','Contacts',0

GO

IF NOT EXISTS(Select Top 1 1 FROM Permissions WHERE [Key]='send-email-from-existing-templates')
Insert Into Permissions(PermissionName,[Key],Category,IsRoleSpecific)
Select 'Send Email From Existing Templates','send-email-from-existing-templates','Contacts',0

GO

IF NOT EXISTS(Select Top 1 1 FROM Permissions WHERE [Key]='send-email-from-theme-library')
Insert Into Permissions(PermissionName,[Key],Category,IsRoleSpecific)
Select 'Send Email From Theme Library','send-email-from-theme-library','Contacts',0

GO

INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'send-email-quick-message'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
  

GO

INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'send-email-from-existing-templates'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdRole NOT IN(Select IdRole FROM roles Where IdWebsite=562 AND RoleName='Default Agent')


GO

INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'send-email-from-theme-library'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdRole NOT IN(Select IdRole FROM roles Where IdWebsite=562 AND RoleName='Default Agent')


