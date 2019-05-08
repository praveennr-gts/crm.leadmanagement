SELECT DISTINCT IdContact
INTO #TempContacts
FROM Contact
WHERE IdAccountGroup = 526
	AND IdAccount <> 537
GO

UPDATE Contact
SET IdAccount = 537
WHERE IdContact IN (
		SELECT IdContact
		FROM #TempContacts
		)
GO

INSERT INTO ContactChangeLogs (
	IdContact
	,[Action]
	,[Source]
	)
SELECT IdContact
	,'update'
	,'idaccount-update'
FROM #TempContacts
GO

DROP TABLE #TempContacts
GO
