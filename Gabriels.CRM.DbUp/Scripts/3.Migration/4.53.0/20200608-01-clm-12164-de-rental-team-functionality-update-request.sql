UPDATE ACR
SET ACR.IdRole = R.IdRole
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
INNER JOIN Roles R ON R.IdWebsite = 526
	AND R.RoleName = 'Clearing Center Consultant'
WHERE A.Email IN (
		'erin.glaser@elliman.com'
		,'hgavzie@elliman.com'
		)

DECLARE @Output TABLE (IdContact INT)

INSERT INTO ContactSecondaryOwners (
	IdContact
	,IdAppUser
	,IdAccountGroup
	,IdAccount
	,IdAgent
	,AssignmentType
	,AccountHierarchy
	,DateAssigned
	)
OUTPUT INSERTED.IdContact
INTO @Output(IdContact)
SELECT C.IdContact
	,A.IdAppUser
	,A.IdAccountGroup
	,A.IdAccount
	,A.IdRecord
	,'clearing-center'
	,A.AccountHierarchy
	,C.DateCreated
FROM Contact C
INNER JOIN AppUser A ON C.IdAgent = A.IdRecord
	AND A.IdAccountGroup = C.IdAccountGroup
WHERE A.Email IN (
		'erin.glaser@elliman.com'
		,'hgavzie@elliman.com'
		)
	AND C.Active = 1

UPDATE C
SET C.IdAgent = ''
FROM Contact C
INNER JOIN @Output T ON C.IdContact = T.IdContact

INSERT INTO ContactChangeLogs (
	IdContact
	,Action
	,IsProcessed
	,Source
	)
SELECT IdContact
	,'Update'
	,0
	,'Manual'
FROM @Output
