IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'add-workflow'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'add-workflow'
		,'Add Workflow'
		,'Campaigns'
		,0

GO 

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'edit-workflow'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'edit-workflow'
		,'Edit Workflow'
		,'Campaigns'
		,0
		
GO

----add-workflow should not be assigned to CIRE agents
		
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'add-workflow'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdRole IN(select b.IdRole from Permissions a
inner join RolePermissions b
on a.IdPermission=b.IdPermission
where a.[key]='add-edit-workflow' 
and b.IdRole NOT IN(Select IdRole FROM Roles WHERE IdWebsite=170 AND RoleName IN('Default Agent','Default Agent NYC')))
	AND RP.IdRole IS NULL
GO


INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'edit-workflow'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdRole IN(select b.IdRole from Permissions a
inner join RolePermissions b
on a.IdPermission=b.IdPermission
where a.[key]='add-edit-workflow')
	AND RP.IdRole IS NULL
GO

Delete From RolePermissions Where IdPermission IN(
Select IdPermission FROM Permissions WHERE [KEY]='add-edit-workflow')

GO

Delete FROM Permissions WHERE [KEY]='add-edit-workflow'