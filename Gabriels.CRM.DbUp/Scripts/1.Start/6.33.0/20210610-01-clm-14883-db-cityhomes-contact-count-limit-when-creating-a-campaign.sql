IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-send-email-contact-status'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Send Email Contact Status'
		,'view-send-email-contact-status'
		,'Send Email'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-send-email-contact-tag'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Send Email Contact Tag'
		,'view-send-email-contact-tag'
		,'Send Email'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-send-email-contact-type'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Send Email Contact Type'
		,'view-send-email-contact-type'
		,'Send Email'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [Key] = 'view-send-email-lead-source'
		)
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Send Email Lead Source'
		,'view-send-email-lead-source'
		,'Send Email'


DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-send-email-contact-status'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE  RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-send-email-contact-tag'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE  RP.IdRole IS NULL

SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-send-email-contact-type'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE  RP.IdRole IS NULL AND R.IdWebsite <> 618


SELECT @IdPermission = IdPermission
FROM Permissions
WHERE [KEY] = 'view-send-email-lead-source'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,@IdPermission
FROM Roles R
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = @IdPermission
WHERE  RP.IdRole IS NULL AND R.IdWebsite <> 618