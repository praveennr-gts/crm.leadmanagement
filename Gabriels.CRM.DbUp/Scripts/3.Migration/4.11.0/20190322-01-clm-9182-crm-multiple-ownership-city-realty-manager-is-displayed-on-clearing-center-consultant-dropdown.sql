DELETE ACR
FROM Roles R
INNER JOIN AppUser_Context_Roles ACR ON R.IdRole = ACR.IdRole
INNER JOIN AppUser_Contexts AC ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Appuser A ON AC.IdAppUser = A.IdAppUser
WHERE IdWebsite = 526
	AND A.Email = 'kevin.thomas@elliman.com'
	AND A.IdAccountGroup = 526
	AND R.RoleName = 'Clearing Center Manager'
GO