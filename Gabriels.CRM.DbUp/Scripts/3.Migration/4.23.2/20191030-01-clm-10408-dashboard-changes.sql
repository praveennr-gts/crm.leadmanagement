UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewListingsWidget', 'true')
FROM Configuration_Feature A
WHERE IdAccountGroup = 10
	AND IdAccount = 3336

INSERT INTO RolePermissions (
    IdRole
    ,IdPermission
    )
SELECT R.IdRole
    ,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'view-followup-lead'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
    AND RP.IdPermission = P.IdPermission
WHERE RP.IdRole IS NULL
    AND R.IdWebsite = 0
    AND R.RoleName in ('Master Admin', 'Default Agent')
GO