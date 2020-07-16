IF NOT EXISTS(Select 1 FROM TemplatesTags Where Name='Marketing Automation') 
Insert Into TemplatesTags(IdTemplateTag,Name)
Select 2,'Marketing Automation'

GO

IF NOT EXISTS(Select 1 FROM Permissions where [key]='manage-marketing-automation-templates')
Insert Into Permissions([Key],PermissionName,Category,IsRoleSpecific)
Select 'manage-marketing-automation-templates','Manage Marketing Automation Templates','Listing',0

GO

IF NOT EXISTS(Select 1 FROM Permissions where [key]='manage-marketing-automation-settings')
Insert Into Permissions([Key],PermissionName,Category,IsRoleSpecific)
Select 'manage-marketing-automation-settings','Manage Marketing Automation Settings','Listing',0

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMarketingAutomation', 'true')
WHERE IdAccountGroup =10 AND IdAccount=948

GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN( 'manage-marketing-automation-templates','manage-marketing-automation-settings')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite=258
AND R.RoleName='Master Admin'


IF NOT EXISTS(Select 1 FROM TemplatesTags Where Name='Marketing Automation') 
Insert Into TemplatesTags(IdTemplateTag,Name)
Select 2,'Marketing Automation'

GO

IF NOT EXISTS(Select 1 FROM Permissions where [key]='manage-marketing-automation-templates')
Insert Into Permissions([Key],PermissionName,Category,IsRoleSpecific)
Select 'manage-marketing-automation-templates','Manage Marketing Automation Templates','Listing',0

GO

IF NOT EXISTS(Select 1 FROM Permissions where [key]='manage-marketing-automation-settings')
Insert Into Permissions([Key],PermissionName,Category,IsRoleSpecific)
Select 'manage-marketing-automation-settings','Manage Marketing Automation Settings','Listing',0

GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMarketingAutomation', 'true')
WHERE IdAccountGroup =10 AND IdAccount=948

GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN( 'manage-marketing-automation-templates','manage-marketing-automation-settings')
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite=258
AND R.RoleName='Master Admin'


