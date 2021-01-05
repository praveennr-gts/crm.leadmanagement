UPDATE Contact
SET Unengaged = 0
WHERE Active = 1
	AND Unengaged IS NULL

UPDATE Queue_DripEmail
SET ExcludeUnengagedContacts = 0
WHERE ProcessStatus >= 0
	AND ScheduledDateTime >= GETDATE()
	AND ExcludeUnengagedContacts IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UnengagedContacts
		WHERE IdWebsite = 0
		)
	INSERT INTO Configuration_UnengagedContacts (
		IdWebsite
		,NoOfUnopenedEmails
		,NoOfDays
		)
	SELECT 0
		,11
		,10
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableUnengagedContacts', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 0

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'exclude-unengaged-contacts'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'exclude-unengaged-contacts'
		,'Exclude Unengaged Contacts'
		,'Contacts'

SELECT DISTINCT R.IdRole
INTO #Roles_CLM_11299
FROM vw_AppUser_AppUserContexts A
INNER JOIN AppUser_Context_Roles AC ON AC.IdAppUserContext = A.IdAppUserContext
INNER JOIN Roles R ON R.IdRole = AC.IdRole
WHERE A.Active = 'Y'
	AND R.IdWebsite = 170

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM #Roles_CLM_11299 R
INNER JOIN [Permissions] P ON [Key] = 'exclude-unengaged-contacts'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
GO
