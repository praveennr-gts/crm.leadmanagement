DECLARE @Roles TABLE (IdRole INT)
DECLARE @IdPermission INT

SELECT @IdPermission = IdPermission
FROM [Permissions]
WHERE [Key] = 'exclude-unengaged-contacts'

INSERT INTO @Roles (IdRole)
SELECT DISTINCT R.IdRole
FROM vw_AppUser_AppUserContexts AC
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE R.IdWebsite = 561
	AND AC.Active = 'Y'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT A.IdRole
	,A.IdPermission
FROM (
	SELECT T.IdRole
		,@IdPermission IdPermission
	FROM @Roles T
	LEFT JOIN RolePermissions RP ON RP.IdRole = T.IdRole
		AND RP.IdPermission = @IdPermission
	WHERE RP.IdRole IS NULL
	) A

UPDATE Configuration_Feature
SET [Configuration] = JSON_MODIFY([Configuration], '$.enableUnengagedContacts', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 83246
GO