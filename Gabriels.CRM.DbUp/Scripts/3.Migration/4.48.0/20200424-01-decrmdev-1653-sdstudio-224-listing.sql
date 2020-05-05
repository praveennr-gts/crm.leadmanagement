DELETE
FROM AppUser_Contexts_Accounts
WHERE AccountHierarchy NOT LIKE CAST(IdAccountGroup AS VARCHAR) + '%'

INSERT INTO AppUser_Contexts_Accounts (
	IdAppUserContext
	,IdAccountGroup
	,IdAccount
	,AccountHierarchy
	)
SELECT AC.IdAppUserContext
	,AC.IdAccountGroup
	,AC.IdAccount
	,CWA.AccountHierarchy
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
	AND A.RecordType = 2
INNER JOIN Cache_ParentAccounts CP ON CP.IdAccountGroup = A.IdAccountGroup
	AND CP.IdAccount = A.IdAccount
INNER JOIN Cache_Websites_AccountHierarchy CWA ON CWA.IdWebsite = CP.ClientIdWebsite
LEFT JOIN AppUser_Contexts_Accounts AA ON AC.IdAppUserContext = AA.IdAppUserContext
	AND AA.AccountHierarchy = CWA.AccountHierarchy
WHERE AA.IdAppUserContext IS NULL

INSERT INTO AppUser_Contexts_Accounts (
	IdAppUserContext
	,IdAccountGroup
	,IdAccount
	,AccountHierarchy
	)
SELECT AC.IdAppUserContext
	,AC.IdAccountGroup
	,AC.IdAccount
	,A.AccountHierarchy
FROM AppUser_Contexts AC
INNER JOIN AppUser A ON A.IdAppUser = AC.IdAppUser
LEFT JOIN AppUser_Contexts_Accounts AA ON AC.IdAppUserContext = AA.IdAppUserContext
WHERE AA.IdAppUserContext IS NULL
GO
