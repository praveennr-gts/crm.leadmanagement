IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 1030
		)
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,Name
		,Description
		)
	SELECT 1030
		,'DE Consultant Template'
		,'DE Consultant Template'
GO

IF (db_name() = 'CRM')
	UPDATE EmailTemplate
	SET IdEmailTemplateType = 1030
	WHERE IdEmailTemplate IN (
			34084
			,34085
			,34086
			,34087
			,34088
			,51571
			,52198
			)
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-consultant-templates'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 
		'View Consultant Templates'
		,'view-consultant-templates'
		,'Templates'
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-consultant-templates'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
	AND R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)