IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-marketing-templates'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		,IsRoleSpecific
		)
	SELECT 'View Marketing Templates'
		,'view-marketing-templates'
		,'Templates'
		,0

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-marketing-templates'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE R.IdWebsite IN (
		170
		,606
		,600
		)
	AND RP.IdRole IS NULL

IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 26
		)
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,Name
		,Description
		)
	SELECT 26
		,'Non Listing Marketing'
		,'Non Listing Marketing'