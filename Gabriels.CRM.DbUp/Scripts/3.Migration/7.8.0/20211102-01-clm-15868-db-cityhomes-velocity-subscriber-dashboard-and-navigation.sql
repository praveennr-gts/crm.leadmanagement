INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-lead-summary-widget'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 680
	AND R.RoleName IN ('Master Admin','FullVelocitySubscriptionAgent')
	AND RP.IdRole IS NULL
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableConfluenceHelp', 'true')
WHERE IdAccountGroup = 680
GO

DELETE RP
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-mls-listing'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 680
GO
	
IF EXISTS (
		SELECT TOP 1 1
		FROM Role_Features
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE IdWebsite = 680
					AND RoleName IN ('Master Admin')
				)
		)
BEGIN
	UPDATE Role_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'allowGoogleSync', 'true')
	WHERE IdRole IN (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('Master Admin')
			)
END
ELSE
BEGIN
	INSERT INTO Role_Features (
		IdRole
		,Features
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('Master Admin')
			)
		,'{"allowGoogleSync":true}'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Role_Features
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE IdWebsite = 680
					AND RoleName IN ('FullVelocitySubscriptionAgent')
				)
		)
BEGIN
	UPDATE Role_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'allowGoogleSync', 'true')
	WHERE IdRole IN (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('FullVelocitySubscriptionAgent')
			)
END
ELSE
BEGIN
	INSERT INTO Role_Features (
		IdRole
		,Features
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('FullVelocitySubscriptionAgent')
			)
		,'{"allowGoogleSync":true}'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Role_Features
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE IdWebsite = 680
					AND RoleName IN ('Master Admin')
				)
		)
BEGIN
	UPDATE Role_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'allowExchangeSync', 'true')
	WHERE IdRole IN (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('Master Admin')
			)
END
ELSE
BEGIN
	INSERT INTO Role_Features (
		IdRole
		,Features
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('Master Admin')
			)
		,'{"allowExchangeSync":true}'
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Role_Features
		WHERE IdRole IN (
				SELECT IdRole
				FROM Roles
				WHERE IdWebsite = 680
					AND RoleName IN ('FullVelocitySubscriptionAgent')
				)
		)
BEGIN
	UPDATE Role_Features
	SET Features = dbo.fn_UpdateConfiguration(Features, 'allowExchangeSync', 'true')
	WHERE IdRole IN (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('FullVelocitySubscriptionAgent')
			)
END
ELSE
BEGIN
	INSERT INTO Role_Features (
		IdRole
		,Features
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 680
				AND RoleName IN ('FullVelocitySubscriptionAgent')
			)
		,'{"allowExchangeSync":true}'
END
GO