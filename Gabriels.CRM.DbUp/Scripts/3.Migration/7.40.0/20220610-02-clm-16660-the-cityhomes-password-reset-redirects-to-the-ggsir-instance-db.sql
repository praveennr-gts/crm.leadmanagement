UPDATE Log_LoginRequest
SET IdWebsite = c.IdWebsite
FROM Log_LoginRequest a
INNER JOIN vw_AppUser_AppUserContexts b ON a.Email = b.Email
INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
	AND b.IdAccount = c.IdAccount
WHERE b.DefaultContext = 1
GO

UPDATE Log_LoginRequest
SET IdAppuser = b.IdAppuser
FROM Log_LoginRequest a
INNER JOIN vw_AppUser_AppUserContexts b ON a.Email = b.Email
WHERE b.DefaultContext = 1
GO

ALTER TABLE dbo.Appuser
DROP CONSTRAINT PK_AppUser