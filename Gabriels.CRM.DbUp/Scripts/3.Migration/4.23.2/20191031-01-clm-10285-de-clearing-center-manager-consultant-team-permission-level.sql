INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN('add-edit-teams','delete-team','view-teams','view-team-users')
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
    AND R.IdWebsite = 526
    AND R.RoleName  in('Clearing Center Manager','City Realty Manager')

Go


INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN('view-teams','view-team-users')
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL

Go

delete from RolePermissions where IdRole IN(Select IdRole from Roles Where RoleName IN('Clearing Center Consultant','City Realty Consultant'))
and IdPermission IN(Select IdPermission from [Permissions] where [Key] IN('add-edit-teams','delete-team'))

Go

