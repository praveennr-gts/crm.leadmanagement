DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 562
	AND R.RoleName = 'Default Agent'
	AND P.[Key] = 'view-template'
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCompanyBlankTemplate', 'false')
WHERE IdAccountGroup = 562
GO

UPDATE TemplateTheme
SET Active = 'N'
WHERE IdAccountGroup = 562
	AND [Name] = 'AGENT INTRODUCTION'
GO

UPDATE EmailTemplate
SET Active = 'N'
	,DateModified = GETDATE()
WHERE IdAccountGroup = 562
	AND Active = 'Y'
	AND IdEmailTemplateType IN (
		20
		,25
		)
GO

