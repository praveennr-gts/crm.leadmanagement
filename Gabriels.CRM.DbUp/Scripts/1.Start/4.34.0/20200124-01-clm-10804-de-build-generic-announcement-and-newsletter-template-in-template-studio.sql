IF OBJECT_ID('Configuration_TemplateTheme') IS NULL
BEGIN
	CREATE TABLE Configuration_TemplateTheme (
		IdWebsite INT NOT NULL
		,ShowDefaultThemes BIT
		)

ALTER TABLE Configuration_TemplateTheme ADD CONSTRAINT PK_Configuration_TemplateTheme PRIMARY KEY (IdWebsite)
END
GO

INSERT INTO Configuration_TemplateTheme (
	IdWebsite
	,ShowDefaultThemes
	)
SELECT A.IdWebsite
	,A.ShowDefaultThemes
FROM (
	SELECT 0 IdWebsite
		,1 ShowDefaultThemes
	
	UNION ALL
	
	SELECT 526 IdWebsite
		,0 ShowDefaultThemes
	) A
LEFT JOIN Configuration_TemplateTheme C ON A.IdWebsite = C.IdWebsite
WHERE C.IdWebsite IS NULL

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCKEditorTemplateCreation', 'false')
WHERE IdAccountGroup = 526

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCKEditorTemplateCreation', 'true')
WHERE IdAccountGroup != 526

INSERT INTO [Permissions] (
	[Key]
	,PermissionName
	,Category
	,IsRoleSpecific
	)
SELECT A.[Key]
	,A.PermissionName
	,A.Category
	,A.IsRoleSpecific
FROM (
	SELECT 'view-template-clone-button' [Key]
		,'View Template Clone Button' PermissionName
		,'Templates' Category
		,0 IsRoleSpecific
	
	UNION ALL
	
	SELECT 'view-template-share-button' [Key]
		,'View Template Share Button' PermissionName
		,'Templates' Category
		,0 IsRoleSpecific
	
	UNION ALL
	
	SELECT 'view-template-settings-button' [Key]
		,'View Template Settings Button' PermissionName
		,'Templates' Category
		,0 IsRoleSpecific
	) A
LEFT JOIN [Permissions] P ON A.[Key] = P.[Key]
WHERE P.[Key] IS NULL

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-template-clone-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'clone-templates'
INNER JOIN RolePermissions RP1 ON RP1.IdRole = R.IdRole
	AND RP1.IdPermission = P.IdPermission
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = R.IdRole
	AND RP2.IdPermission = @IdPermission
WHERE RP2.IdRole IS NULL
	AND R.IdWebsite != 526

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-template-share-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT DISTINCT R.IdRole
	,@IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN (
		'share-templates-with-everyone'
		,'share-templates-with-specific-users'
		)
INNER JOIN RolePermissions RP1 ON RP1.IdRole = R.IdRole
	AND RP1.IdPermission = P.IdPermission
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = R.IdRole
	AND RP2.IdPermission = @IdPermission
WHERE RP2.IdRole IS NULL
	AND R.IdWebsite != 526

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'view-template-settings-button'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'edit-template-email-settings-custom-sender'
INNER JOIN RolePermissions RP1 ON RP1.IdRole = R.IdRole
	AND RP1.IdPermission = P.IdPermission
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = R.IdRole
	AND RP2.IdPermission = @IdPermission
WHERE RP2.IdRole IS NULL
	AND R.IdWebsite != 526
GO
