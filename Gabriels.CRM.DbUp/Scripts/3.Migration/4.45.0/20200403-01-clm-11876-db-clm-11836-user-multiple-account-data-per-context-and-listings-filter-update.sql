 INSERT INTO AppUser_Contexts_Accounts (
	IdAppUserContext
	,IdAccountGroup
	,IdAccount
	,IdAgent
	,AccountHierarchy
	)
SELECT AC.IdAppUserContext
	,AC.IdAccountGroup
	,AC.IdAccount
	,AC.IdAgent
	,A.AccountHierarchy
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
LEFT JOIN AppUser_Contexts_Accounts AA ON AC.IdAppUserContext = AA.IdAppUserContext
WHERE AA.IdAppUserContext IS NULL
GO
