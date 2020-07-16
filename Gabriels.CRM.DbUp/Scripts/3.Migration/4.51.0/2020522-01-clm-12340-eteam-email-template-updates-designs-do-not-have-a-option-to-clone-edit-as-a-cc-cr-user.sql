INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN('add-edit-templates','view-template-clone-button')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite = 526
AND R.RoleName IN('City Realty Consultant','City Realty Manager','Clearing Center Manager','Clearing Center Consultant')