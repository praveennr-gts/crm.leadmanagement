UPDATE ACR
SET ACR.IdRole = R.IdRole
FROM AppUser_Context_Roles ACR
INNER JOIN AppUser_Contexts AC ON ACR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN AppUser A ON AC.IdAppUser = A.IdAppUser
INNER JOIN Roles R ON R.IdWebsite = 616
	AND R.RoleName = 'Master Admin'
WHERE A.Email = 'lvargo@kurfiss.com'
	AND A.Active = 'Y'

UPDATE AC
SET AC.[Name] = 'Master Admin'
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON AC.IdAppUser = A.IdAppUser
WHERE A.Email = 'lvargo@kurfiss.com'
	AND A.Active = 'Y'

UPDATE AppUser
SET RecordType = 3
WHERE Email = 'lvargo@kurfiss.com'
	AND Active = 'Y'

UPDATE Configuration_Feature
SET NotificationEmail = 'lvargo@kurfiss.com'
WHERE IdAccountGroup = 10
	AND IdAccount = 749
GO
