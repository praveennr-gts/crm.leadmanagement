IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Agent - Admin'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		,RoleLevel
		)
	SELECT 'Agent - Admin'
		,170
		,1
END

DECLARE @IdRole INT

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 170
	AND RoleName = 'Agent - Admin'

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole
	,RP.IdPermission
FROM RolePermissions RP
INNER JOIN Roles R ON RP.IdRole = R.IdRole
LEFT JOIN RolePermissions RP2 ON RP2.IdPermission = RP.IdPermission
	AND RP2.IdRole = @IdRole
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Default Agent'
	AND RP2.IdRole IS NULL

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole
	,P.IdPermission
FROM [Permissions] P
LEFT JOIN RolePermissions RP ON RP.IdRole = @IdRole
	AND P.IdPermission = RP.IdPermission
WHERE P.[Key] IN (
		'manage-users'
		,'login-as-user'
		)
	AND RP.IdRole IS NULL

UPDATE ACR
SET ACR.IdRole = @IdRole
FROM AppUser_Context_Roles ACR
INNER JOIN AppUser_Contexts AC ON ACR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
WHERE A.Email = 'srobinett@christies.com'

UPDATE AC
SET AC.[Name] = 'Agent - Admin'
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
WHERE A.Email = 'srobinett@christies.com'
GO
