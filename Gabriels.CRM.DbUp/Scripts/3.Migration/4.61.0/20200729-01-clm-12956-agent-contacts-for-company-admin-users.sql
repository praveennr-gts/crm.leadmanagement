UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'allowBrokerAccessAgentContacts', 'false')
FROM Appuser A
INNER JOIN AppUser_Contexts b
ON a.idappuser = b.IdAppUser 
INNER JOIN AppUser_Context_Roles c
ON b.IdAppUserContext = c.IdAppUserContext 
INNER JOIN Roles d
ON c.IdRole = d.IdRole AND d.IdWebsite = 526
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
where d.RoleName = 'Company - Admin' 
AND A.IdAccountGroup = 526
	AND A.Active = 'Y'


INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"allowBrokerAccessAgentContacts":false}'
FROM Appuser A
INNER JOIN AppUser_Contexts b
ON a.idappuser = b.IdAppUser 
INNER JOIN AppUser_Context_Roles c
ON b.IdAppUserContext = c.IdAppUserContext 
INNER JOIN Roles d
ON c.IdRole = d.IdRole AND d.IdWebsite = 526
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND d.RoleName = 'Company - Admin' 
	AND AF.IdAppUser IS NULL
