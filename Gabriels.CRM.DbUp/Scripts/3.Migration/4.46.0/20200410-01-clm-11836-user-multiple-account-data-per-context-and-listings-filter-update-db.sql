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
INNER JOIN Cache_ParentAccounts CP
ON CP.IdAccountGroup=A.IdAccountGroup AND CP.IdAccount=A.IdAccount
INNER JOIN Cache_Websites_AccountHierarchy CWA
ON CWA.IdWebsite=CP.ClientIdWebSite
LEFT JOIN AppUser_Contexts_Accounts AA ON AC.IdAppUserContext = AA.IdAppUserContext AND AA.AccountHierarchy=CWA.AccountHierarchy
WHERE AA.IdAppUserContext IS NULL