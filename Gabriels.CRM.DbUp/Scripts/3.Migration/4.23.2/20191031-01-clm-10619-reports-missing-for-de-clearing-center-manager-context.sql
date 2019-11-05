INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN('view-reports')
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
    AND R.IdWebsite = 526
    AND R.RoleName = 'Clearing Center Manager'
