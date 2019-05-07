SELECT DISTINCT IdContact
INTO #TempContacts
FROM Contact
WHERE idcontact IN (
		SELECT IdContact
		FROM ContactTypes
		WHERE IdContactType IN (
				SELECT IdContactType
				FROM Contact_ContactTypes
				WHERE [key] = 'residential-buyer'
				)
		)
	AND IdAccountGroup = 434
	AND Active = 1
GO

DELETE ContactTypes
WHERE IdContact IN (
		SELECT IdContact
		FROM #TempContacts
		)
	AND IdContactType IN (
		SELECT IdContactType
		FROM Contact_ContactTypes
		WHERE [key] = 'residential-buyer'
		)
GO

INSERT INTO ContactChangeLogs (
	IdContact
	,[Action]
	,[Source]
	)
SELECT IdContact
	,'update'
	,'remove-contacttype'
FROM #TempContacts
GO

DROP TABLE #TempContacts
GO