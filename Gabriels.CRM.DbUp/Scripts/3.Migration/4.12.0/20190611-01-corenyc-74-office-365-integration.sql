UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeSync', 'true')
WHERE IdAccountGroup = 562
	AND IdAccount = 564
GO

UPDATE AE
SET AE.ExchangeSyncEnabled = 1
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
INNER JOIN AppUser_ExchangeSync AE ON A.IdAppUser = AE.IdAppUser
WHERE AC.IdAccountGroup = 562
	AND R.IdWebsite = 0
	AND R.RoleName = 'Default Agent'
	AND A.Active = 'Y'
	AND ISNULL(AE.ExchangeSyncEnabled, 0) = 0
GO

INSERT INTO AppUser_ExchangeSync (
	IdAppUser
	,ExchangeSyncEnabled
	,ExchangeServerSyncEnabled
	,ExchangeSyncAccessToken
	,EnableCalendarSync
	,EnableContactSync
	,EnableEmailSync
	)
SELECT A.IdAppUser
	,1
	,0
	,A.Email
	,1
	,1
	,1	
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
LEFT JOIN AppUser_ExchangeSync AE ON A.IdAppUser = AE.IdAppUser
WHERE AC.IdAccountGroup = 562
	AND R.IdWebsite = 0
	AND R.RoleName = 'Default Agent'
	AND A.Active = 'Y'
	AND AE.IdAppUser IS NULL
GO
