

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON PermissionName IN (
		'Manage Company Send Only Tag'
		,'Associate Company Send Only Tag'
		)
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND R.IdRole = RP.IdRole
WHERE R.IdWebsite = 170
	AND RP.IdPermission IS NULL
	AND R.RoleName = 'Default Agent'
GO

UPDATE Configuration_Tags
SET AccountHierarchy = '170/165/2/169/170'
	,IsCompany = 0
WHERE NAME IN (
		'Company Send Only List - Westchester'
		,'Company Send Only List - Northern New Jersey'
		)
	AND IdAccountGroup = 170
GO

