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
    AND R.RoleName = 'Clearing Center Manager'

Go

delete from RolePermissions where IdRole IN(Select IdRole from Roles Where RoleName='Clearing Center Consultant')
and IdPermission IN(Select IdPermission from [Permissions] where [Key] IN('add-edit-teams','delete-team','view-teams'))

Go

INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN('view-team-users')
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
    AND R.IdWebsite = 526
    AND R.RoleName = 'City Realty Consultant'