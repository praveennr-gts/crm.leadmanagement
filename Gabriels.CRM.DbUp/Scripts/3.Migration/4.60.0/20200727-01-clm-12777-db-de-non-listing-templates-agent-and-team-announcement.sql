UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableNonListingMarketingTemplate', 'true')
WHERE IdAccountGroup = 526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-non-listing-marketing-templates'
		)
BEGIN
	INSERT INTO Permissions (
		[Key]
		,[PermissionName]
		,[Category]
		)
	VALUES (
		'view-non-listing-marketing-templates'
		,'View NonListing Marketing Templates'
		,'Templates'
		)
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-non-listing-marketing-templates'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
	AND RP.IdRole IS NULL
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 1040
		)
BEGIN
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,[Name]
		,[Description]
		)
	VALUES (
		1040
		,'DE NonListing Marketing Template'
		,'DE NonListing Marketing Template'
		)
END
GO