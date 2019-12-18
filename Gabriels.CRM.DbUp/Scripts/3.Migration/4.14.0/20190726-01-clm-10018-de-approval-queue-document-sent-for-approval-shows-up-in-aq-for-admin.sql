IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'AQ Print – Approval Person'
			AND IdWebsite = 526
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'AQ Print – Approval Person'
		,526

DECLARE @IdRole_Print INT

SELECT @IdRole_Print = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'AQ Print – Approval Person'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole_Print
	,RP.IdPermission
FROM Roles R
INNER JOIN RolePermissions RP ON RP.IdRole = R.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdRole = @IdRole_Print
	AND RP2.IdPermission = RP.IdPermission
WHERE R.RoleName = 'Master Admin'
	AND R.IdWebsite = 526
	AND RP2.IdPermission IS NULL

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName NOT IN ('AQ Print – Approval Person')
	AND P.[Key] IN (
		'aq-print-task-admin'
		,'aq-email-task-admin'
		)

DELETE RP
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN ('AQ Print – Approval Person')
	AND P.[Key] IN ('aq-email-task-admin')

UPDATE ACR
SET ACR.IdRole = @IdRole_Print
FROM Appuser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON ACR.IdAppUserContext = AC.IdAppUserContext
WHERE A.Email = 'gentiana.bitici@elliman.com'
GO