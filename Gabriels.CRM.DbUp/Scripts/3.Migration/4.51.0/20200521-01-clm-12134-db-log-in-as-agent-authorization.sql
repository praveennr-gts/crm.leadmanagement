DECLARE @IdRole INT

SELECT @IdRole = IdRole
FROM Roles
WHERE IdWebsite = 526
	AND RoleName = 'Default Agent'

INSERT INTO Configuration_LoginAS
SELECT IdRole
	,@IdRole
	,1
	,CASE 
		WHEN RoleName = 'Company - Admin'
			THEN 1
		ELSE 0
		END
FROM Roles R LEFT JOIN Configuration_LoginAS C ON C.UserIdRole = R.IdRole AND C.LoginAsIdRole = @IdRole
WHERE IdWebsite = 526
	AND RoleName IN (
		'Region - Admin'
		,'Office - Admin'
		,'Company - Admin'
		)
	AND C.UserIdRole IS NULL
	
UPDATE A
SET A.AuthorizeLoginAs = 0
FROM Appuser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON ACR.IdRole = R.IdRole
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND R.RoleName = 'Default Agent'
	
GO
