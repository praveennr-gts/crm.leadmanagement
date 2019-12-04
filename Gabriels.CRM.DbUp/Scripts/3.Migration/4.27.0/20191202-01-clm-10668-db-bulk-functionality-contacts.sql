IF NOT EXISTS(Select Top 1 1 From Permissions Where [key]='bulk-reassign-contacts-agent')
Insert Into Permissions(PermissionName,[key],Category,IsRoleSpecific)
Select 'Bulk Reassign Contacts Agents','bulk-reassign-contacts-agent','Contacts',0

Go

IF NOT EXISTS(Select Top 1 1 From Permissions Where [key]='bulk-edit-contacts-types')
Insert Into Permissions(PermissionName,[key],Category,IsRoleSpecific)
Select 'Bulk Edit Contacts Type','bulk-edit-contacts-types','Contacts',0

Go

IF NOT EXISTS(Select Top 1 1 From Permissions Where [key]='bulk-edit-contacts-status')
Insert Into Permissions(PermissionName,[key],Category,IsRoleSpecific)
Select 'Bulk Edit Contacts Status','bulk-edit-contacts-status','Contacts',0

Go

 INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key]  IN( 'bulk-reassign-contacts-agent','bulk-edit-contacts-types','bulk-edit-contacts-status')
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
    AND R.RoleName = 'Master Admin'
GO


