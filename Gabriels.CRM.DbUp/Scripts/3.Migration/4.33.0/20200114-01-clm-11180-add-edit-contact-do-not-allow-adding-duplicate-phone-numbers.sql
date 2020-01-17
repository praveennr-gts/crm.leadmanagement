SELECT C.IdContact
	,CP.IdContactPhone
	,ROW_NUMBER() OVER (
		PARTITION BY CP.IdContact
		,CP.Phone ORDER BY CP.[Primary] DESC
			,IdPhoneType
		) RN
INTO #Contacts
FROM Contact C
INNER JOIN ContactPhones CP ON C.IdContact = CP.IdContact
WHERE C.IdContact = CP.IdContact
	AND C.Active = 1

DELETE CP
FROM ContactPhones CP
INNER JOIN #Contacts C ON C.IdContactPhone = CP.IdContactPhone
WHERE C.RN > 1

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
FROM #Contacts
WHERE RN > 1
GO
