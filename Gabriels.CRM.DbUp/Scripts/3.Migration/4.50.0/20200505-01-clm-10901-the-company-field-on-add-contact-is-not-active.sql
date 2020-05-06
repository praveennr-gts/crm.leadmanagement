DELETE CC
FROM ContactCompanies CC
LEFT JOIN Contact C ON C.IdCompany = CC.IdCompany
	AND C.Active = 1
WHERE C.IdContact IS NULL

UPDATE ContactCompanies
SET [Name] = LTRIM(RTRIM([Name]))

SELECT IdCompany
	,[Name]
	,IdWebsite
	,0 NewIdCompany
	,ROW_NUMBER() OVER (
		PARTITION BY [Name]
		,IdWebsite ORDER BY EmployeeCount DESC
		) RN
INTO #DuplicateCompanies
FROM ContactCompanies
GO

UPDATE A
SET A.NewIdCompany = B.IdCompany
FROM #DuplicateCompanies A
INNER JOIN #DuplicateCompanies B ON A.Name = B.Name
	AND A.IdWebsite = B.IdWebsite
	AND A.RN <> B.RN
WHERE B.RN = 1
GO

SELECT IdContact
INTO #Contacts_Temp
FROM (
	SELECT DISTINCT A.IdContact
	FROM Contact A
	INNER JOIN #DuplicateCompanies B ON A.IdCompany = B.IdCompany
	WHERE B.NewIdCompany <> 0
	) T
GO

UPDATE A
SET A.IdCompany = B.NewIdCompany
FROM Contact A
INNER JOIN #DuplicateCompanies B ON A.IdCompany = B.IdCompany
WHERE B.NewIdCompany <> 0
GO

INSERT INTO ContactChangeLogs (
	IdContact
	,[Action]
	,[Source]
	,IsProcessed
	)
SELECT IdContact
	,'update'
	,'Manual'
	,0
FROM #Contacts_Temp
GO

DELETE A
FROM ContactCompanies A
INNER JOIN #DuplicateCompanies B ON A.IdCompany = B.IdCompany
WHERE B.NewIdCompany <> 0

DROP TABLE #Contacts_Temp
GO

DROP TABLE #DuplicateCompanies
GO
