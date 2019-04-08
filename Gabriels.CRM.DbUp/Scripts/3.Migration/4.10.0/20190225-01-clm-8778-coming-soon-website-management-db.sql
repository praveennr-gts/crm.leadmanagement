IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 70
		)
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,NAME
		,Description
		)
	SELECT 70
		,'Coming Soon Property Website Template'
		,'Coming Soon Property Website Template'
GO

UPDATE Configuration_Website_Settings
SET PropertyWebsiteComingSoonServiceURL = 'http://172.20.2.55:9001/generateComingSoonPropertyWebsiteUrl'
WHERE idwebsite = 526
GO

IF NOT EXISTS (
		SELECT 1
		FROM Permissions
		WHERE [Key] = 'edit-coming-soon-website'
		)
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	VALUES (
		'edit-coming-soon-website'
		,'edit-coming-soon-website'
		,'Coming Soon'
		)
GO

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [Key] = 'edit-coming-soon-website'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT idrole
	,@IdPermission
FROM Roles
WHERE RoleName = 'Master Admin'
	AND IdWebSite = 526
	AND IdRole NOT IN (
		SELECT IdRole
		FROM RolePermissions
		WHERE IdPermission = @IdPermission
		)
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enablePocketListing', 'true')
WHERE IdAccountGroup = 526
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enableComingSoonWebsite', 'true')
WHERE IdAccountGroup = 526
GO

DECLARE @IdPermission1 INT

SELECT @IdPermission1 = IdPermission
FROM Permissions
WHERE [Key] = 'view-pocket-listing'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT idrole
	,@IdPermission1
FROM Roles
WHERE IdWebSite = 526
	AND IdRole NOT IN (
		SELECT IdRole
		FROM RolePermissions
		WHERE IdPermission = @IdPermission1
		)
GO

