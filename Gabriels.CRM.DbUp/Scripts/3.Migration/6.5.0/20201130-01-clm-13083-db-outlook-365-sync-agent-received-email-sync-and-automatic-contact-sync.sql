INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] IN (
		'exchange-sync'
		,'google-sync'
		)
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite IN (
		170
		,526
		)
	AND R.RoleName IN (
		'Default Agent'
		,'Team Leader'
		)
	AND RP.IdRole IS NULL

IF OBJECT_ID('usp_Utility_ProcessExchangeContact') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_Utility_ProcessExchangeContact
END
GO
