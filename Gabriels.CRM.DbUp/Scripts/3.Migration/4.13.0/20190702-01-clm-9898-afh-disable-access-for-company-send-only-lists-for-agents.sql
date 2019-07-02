IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'send-email-company-send-only-tag'
		)
	INSERT INTO [Permissions] (
		PermissionName
		,Category
		,[Key]
		)
	SELECT 'Send Email Company Send Only Tag'
		,'Tags'
		,'send-email-company-send-only-tag'

DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'send-email-company-send-only-tag'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT RP.IdRole
	,@IdPermission
FROM RolePermissions RP
INNER JOIN Roles R ON R.IdRole = RP.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE P.[Key] = 'send-email'

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 258
	AND R.RoleName NOT IN (
		'Master Admin'
		,'PMP – Designer'
		)
	AND P.IdPermission = @IdPermission
GO

