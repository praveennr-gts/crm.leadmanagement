UPDATE AppUser
SET IdRecord = '83822-admin'
WHERE Email = 'scullaro@gmail.com'

SELECT IdContact
INTO #Contacts
FROM Contact
WHERE IdAccountGroup = 170
	AND IdAgent = '82287-308520'
	AND IdAccount != 82287

UPDATE Contact
SET IdAccount = 82287
	,AccountHierarchy = '170/165/2/169/170/83822/82287'
WHERE IdAccountGroup = 170
	AND IdAgent = '82287-308520'
	AND IdAccount != 82287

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
