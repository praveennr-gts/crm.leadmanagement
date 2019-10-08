INSERT INTO dbo.AppUser_ProfileInfo (
	IdAppUser
	,ProfileImageUrl
	)
SELECT AC.IdAppUser
	,'https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Cire/profile-image.png'
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
LEFT JOIN dbo.AppUser_ProfileInfo AP ON A.IdAppUser = AP.IdAppUser
WHERE R.IdWebsite = 170
	AND A.IdAccountGroup = 170
	AND A.Active = 'Y'
	AND R.RoleName != 'Default Agent'
	AND AP.IdAppUser IS NULL
GO