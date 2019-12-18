UPDATE AppUser
SET IdAccount = 651
	,AccountHierarchy = '526/1/12/651'
WHERE Email = 'melissa.bemis@elliman.com'

UPDATE AC
SET AC.IdAccount = 651
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
WHERE A.Email = 'melissa.bemis@elliman.com'
GO
