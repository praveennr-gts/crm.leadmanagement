DELETE RP
FROM Roles R
INNER JOIN RolePermissions RP ON RP.IdRole = R.IdRole
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		)
	AND P.[Key] IN (
		'add-edit-deal'
		,'delete-deal'
		,'edit-commission'
		)