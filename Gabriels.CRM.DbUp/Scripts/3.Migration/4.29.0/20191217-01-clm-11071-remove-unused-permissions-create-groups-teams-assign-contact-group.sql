DELETE RP
FROM RolePermissions RP
INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
WHERE P.[Key] IN (
		'create-groups-teams'
		,'assign-contact-group'
		)

DELETE
FROM [Permissions]
WHERE [Key] IN (
		'create-groups-teams'
		,'assign-contact-group'
		)
GO