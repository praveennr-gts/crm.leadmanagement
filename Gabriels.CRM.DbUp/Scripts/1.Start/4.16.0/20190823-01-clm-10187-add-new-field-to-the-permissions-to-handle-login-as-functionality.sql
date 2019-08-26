IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Permissions'
			AND COLUMN_NAME = 'IsRoleSpecific'
		)
BEGIN
	ALTER TABLE [Permissions] ADD IsRoleSpecific BIT

	ALTER TABLE [Permissions] ADD CONSTRAINT DF_Permissions_IsRoleSpecific DEFAULT 0
	FOR IsRoleSpecific
END
GO

UPDATE [Permissions]
SET IsRoleSpecific = 0
GO

UPDATE [Permissions]
SET IsRoleSpecific = 1
WHERE [Key] IN (
		'has-manager-behavior'
		,'has-city-realty-manager-behavior'
		,'has-clearing-center-manager-behavior'
		,'has-consultant-behavior'
		,'has-city-realty-consultant-behavior'
		,'has-clearing-center-consultant-behavior'
		,'aq-print-task-admin'
		,'aq-email-task-admin'
		)

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'Master Admin'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'AQ Print – Approval Person'
		)
	AND P.[Key] IN (
		'has-consultant-behavior'
		,'has-city-realty-consultant-behavior'
		,'has-clearing-center-consultant-behavior'
		)

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'Master Admin'
		,'Clearing Center Manager'
		,'AQ Print – Approval Person'
		)
	AND P.[Key] IN (
		'has-manager-behavior'
		,'has-city-realty-manager-behavior'
		)

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN ('Master Admin')
	AND P.[Key] IN (
		'aq-print-task-admin'
		,'aq-email-task-admin'
		)

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN ('City Realty Manager')
	AND P.[Key] IN ('has-manager-behavior')
GO

