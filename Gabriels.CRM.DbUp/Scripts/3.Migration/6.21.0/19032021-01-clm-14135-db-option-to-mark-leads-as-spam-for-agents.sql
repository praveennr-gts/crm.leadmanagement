


IF NOT EXISTS (
		SELECT 1
		FROM Permissions
		WHERE [KEY] LIKE '%mark-contact-as-spam%'
		)
BEGIN
	INSERT INTO Permissions (
		[KEY]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'mark-contact-as-spam'
		,'mark contact as spam'
		,'Contacts'
		,0
END
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT DISTINCT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions p ON p.[key] = 'mark-contact-as-spam'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
WHERE IdWebsite = 526
	AND R.RoleName NOT IN (
		'City Realty Consultant'		
		,'Clearing Center Consultant'
		)
	AND RP.IdPermission IS NULL
GO


	UPDATE Configuration_Feature
	SET [Configuration] = JSON_MODIFY([Configuration], '$.enableMarkEmailAsSpam', 'true')

GO


	UPDATE Configuration_Feature
	SET [Configuration] = JSON_MODIFY([Configuration], '$.spamEmailsLimit', 500)

GO

