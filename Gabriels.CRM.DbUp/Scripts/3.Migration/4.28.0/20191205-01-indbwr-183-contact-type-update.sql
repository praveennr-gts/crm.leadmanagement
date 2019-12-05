DECLARE @IdContactType INT

SELECT @IdContactType = IdContactType
FROM Configuration_Website_ContactTypes
WHERE IdWebsite = 0
	AND [Name] = 'International Buyer'

SELECT C.IdContact
INTO #Contacts
FROM Contact C
LEFT JOIN ContactTypes CT ON C.IdContact = CT.IdContact
WHERE C.Active = 1
	AND C.IdAccountGroup = 598
	AND CT.IdContact IS NULL

INSERT INTO ContactTypes (
	IdContact
	,IdContactType
	)
SELECT C.IdContact
	,@IdContactType
FROM #Contacts C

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
