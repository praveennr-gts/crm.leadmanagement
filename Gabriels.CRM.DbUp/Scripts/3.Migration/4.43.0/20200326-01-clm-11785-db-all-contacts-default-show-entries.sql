INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"configDefaultContactManagerRecordCount":100}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Consultant'
		,'Clearing Center Manager'
		)
	AND AF.IdAppUser IS NULL
GO
