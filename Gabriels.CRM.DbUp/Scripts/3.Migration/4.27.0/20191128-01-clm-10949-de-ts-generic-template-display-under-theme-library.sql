UPDATE TemplateTheme
SET ThemeFlag = 'lead'
WHERE [Name] = 'Generic Announcement'
	AND IdAccountGroup = 526
	AND Active = 'Y'
	AND DeploymentEnvironment = 'PROD'
GO
