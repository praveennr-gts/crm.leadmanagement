INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT c.IdAppUser
	,'{"enableMarkEmailAsSpam":false}'
FROM Roles a
INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
INNER JOIN AppUser_Contexts c ON b.IdAppUserContext = c.IdAppUserContext
LEFT JOIN AppUser_Features d ON c.IdAppUser = d.IdAppUser
WHERE IdWebsite = 526
	AND RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
		)
	AND d.IdAppUser IS NULL

UPDATE a
SET a.Features = JSON_MODIFY(a.Features, '$.enableMarkEmailAsSpam', 'false')
FROM AppUser_Features a
INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
INNER JOIN Roles d ON c.IdRole = d.IdRole
WHERE IdWebsite = 526
	AND RoleName IN (
		'City Realty Consultant'
		,'Clearing Center Consultant'
		)