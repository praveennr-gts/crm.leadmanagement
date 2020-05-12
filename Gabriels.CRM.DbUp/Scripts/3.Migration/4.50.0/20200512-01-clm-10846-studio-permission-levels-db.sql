IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'Company - Admin'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Company - Admin'
		,526
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'Company - Admin'
		)
BEGIN
	INSERT INTO dbo.[RolePermissions] (
		IdRole
		,IdPermission
		)
	SELECT RO.IdRole
		,RP.IdPermission
	FROM dbo.[RolePermissions] RP
	INNER JOIN ROLES R ON RP.IdRole = R.IdRole
		AND R.RoleName = 'Master Admin'
	LEFT JOIN Roles RO ON RO.RoleName = 'Company - Admin'
	WHERE R.IdWebsite = 526
END
GO

UPDATE Roles
SET RoleName = 'Region - Admin'
WHERE IdWebsite = 526
	AND RoleName = 'Admin - General Manager'
GO

UPDATE AUC
SET AUC.Name = 'Region - Admin'
FROM Appuser AU
INNER JOIN AppUser_Contexts AUC ON AU.IdAppUser = AUC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AUC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Region - Admin'
GO

UPDATE Roles
SET RoleName = 'Office - Admin'
WHERE IdWebsite = 526
	AND RoleName = 'Assistant Administrator'
GO

UPDATE AUC
SET AUC.Name = 'Office - Admin'
FROM Appuser AU
INNER JOIN AppUser_Contexts AUC ON AU.IdAppUser = AUC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AUC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Office - Admin'
GO

DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'login-as-user'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'Company - Admin'
		,'Region - Admin'
		,'Office - Admin'
		)
GO