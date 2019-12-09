SELECT IdContact
INTO #Contact
FROM Contact C
WHERE C.IdContactStatus IN (
		20
		,90
		)
	AND C.IdAccountGroup = 526
	AND C.Active = 1

UPDATE C
SET C.IdContactStatus = CC.IdContactStatus
FROM Contact C
INNER JOIN Configuration_ContactStatus CC ON CC.[Name] = 'Warm'
WHERE C.IdContactStatus = 20
	AND C.IdAccountGroup = 526
	AND C.Active = 1
	AND CC.IdWebsite = 526

UPDATE C
SET C.IdContactStatus = CC.IdContactStatus
FROM Contact C
INNER JOIN Configuration_ContactStatus CC ON CC.[Name] = 'Hold'
WHERE C.IdContactStatus = 90
	AND C.IdAccountGroup = 526
	AND C.Active = 1
	AND CC.IdWebsite = 526

INSERT INTO ContactChangeLogs (
	IdContact
	,Action
	,IsProcessed
	,Source
	,DateCreated
	)
SELECT IdContact
	,'Update'
	,0
	,'Manual'
	,GETDATE()
FROM #Contact

DELETE CA
FROM Configuration_ContactStatus_AppUser CA
INNER JOIN Configuration_ContactStatus C ON CA.IdContactStatus = C.IdContactStatus
WHERE C.IdWebsite = 526
	AND C.[Name] IN (
		'Engaged'
		,'Dead'
		)

DELETE
FROM Configuration_ContactStatus
WHERE IdWebsite = 526
	AND [Name] IN (
		'Engaged'
		,'Dead'
		)
GO
