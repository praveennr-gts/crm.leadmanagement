SELECT C.IdContact
INTO #Contact
FROM Contact C
INNER JOIN ContactSecondaryOwners CS ON C.IdContact = CS.IdContact
INNER JOIN Lead L ON C.IdContact = L.IdContact
WHERE C.IdAccountGroup = 526
	AND C.Active = 1
	AND L.LeadFlag <> 'Company Lead'

UPDATE L
SET L.LeadFlag = 'Company Lead'
FROM Contact C
INNER JOIN ContactSecondaryOwners CS ON C.IdContact = CS.IdContact
INNER JOIN Lead L ON C.IdContact = L.IdContact
WHERE C.IdAccountGroup = 526
	AND C.Active = 1
	AND L.LeadFlag <> 'Company Lead'

INSERT INTO ContactChangeLogs (
	IdContact
	,[Action]
	,IsProcessed
	,[Source]
	)
SELECT IdContact
	,'Update'
	,0
	,'Manual'
FROM #Contact
GO
