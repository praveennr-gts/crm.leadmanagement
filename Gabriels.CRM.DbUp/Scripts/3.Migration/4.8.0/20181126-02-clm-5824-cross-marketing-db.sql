UPDATE
	Configuration_Feature
SET
	Configuration = dbo.[fn_UpdateConfiguration](
		Configuration,
		'enableCrossMarketing',
		'true'
	)
WHERE
	IdAccountGroup = 526
	
IF NOT EXISTS (
		SELECT 1
		FROM TemplatesTags
		WHERE NAME = 'Cross Marketing'
		)
	INSERT INTO TemplatesTags (
		IdTemplateTag
		,NAME
		)
	SELECT 1
		,'Cross Marketing'
GO

IF NOT EXISTS (
		SELECT 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'set-cross-marketing-templates'
		)
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'set-cross-marketing-templates'
		,'Set Cross Marketing Templates'
		,'Listings'
GO

IF NOT EXISTS (
		SELECT 1
		FROM Permissions WITH (NOLOCK)
		WHERE [Key] = 'enable-listing-cross-marketing'
		)
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'enable-listing-cross-marketing'
		,'Enable Listing Cross Marketing'
		,'Listings'
GO

DECLARE @Permission1 INT

SELECT @Permission1 = IdPermission
FROM Permissions WITH (NOLOCK)
WHERE [Key] = 'set-cross-marketing-templates'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT DISTINCT c.IdRole
	,@Permission1
FROM appuser a
INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
WHERE RecordType IN (
		3
		,4
		)
	AND NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = C.IdRole
			AND IdPermission = @Permission1
		)
GO

DECLARE @Permission2 INT

SELECT @Permission2 = IdPermission
FROM Permissions WITH (NOLOCK)
WHERE [Key] = 'enable-listing-cross-marketing'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT DISTINCT c.IdRole
	,@Permission2
FROM appuser a
INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
WHERE RecordType IN (
		3
		,4
		)
	AND NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = C.IdRole
			AND IdPermission = @Permission2
		)
