SELECT C.IdContact
INTO #Contacts
FROM Contact C
INNER JOIN ContactTag CT ON C.IdContact = CT.IdContact
INNER JOIN Configuration_Tags M ON CT.IdTag = M.IdTag
WHERE C.Active = 1
	AND C.AccountHierarchy = '526/526/1'
	AND C.IdAgent = ''
	AND M.[Key] = 'all-de-agents-nyc-46944'

UPDATE Configuration_Tags
SET AccountHierarchy = '526/526/1/777/4'
	,IdAccount = 4
WHERE [Key] = 'all-de-agents-nyc-46944'

UPDATE C
SET C.AccountHierarchy = '526/526/1/777/4'
	,IdAccount = 4
FROM Contact C
INNER JOIN #Contacts T ON C.IdContact = T.IdContact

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
FROM #Contacts
GO