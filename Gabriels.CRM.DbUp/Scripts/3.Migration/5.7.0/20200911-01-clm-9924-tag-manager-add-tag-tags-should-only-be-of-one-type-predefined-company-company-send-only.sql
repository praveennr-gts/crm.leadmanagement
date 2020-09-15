CREATE TABLE #Contact_CLM_9924 (IdContact INT)

INSERT INTO #Contact_CLM_9924
SELECT CT.IdContact
FROM ContactTag CT
INNER JOIN Configuration_Tags C ON CT.IdTag = C.IdTag
INNER JOIN Contact T ON CT.IdContact = T.IdContact
	AND T.Active = 1
WHERE C.IsPredefined = 1
	AND C.IsCompany = 1
	AND C.AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND C.AccountHierarchy NOT LIKE '526/526/'

INSERT INTO #Contact_CLM_9924
SELECT CT.IdContact
FROM ContactTag CT
INNER JOIN Configuration_Tags C ON CT.IdTag = C.IdTag
INNER JOIN Contact T ON CT.IdContact = T.IdContact
	AND T.Active = 1
WHERE C.IsPredefined = 1
	AND C.IsCompanySendOnly = 1
	AND C.AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND C.AccountHierarchy NOT LIKE '526/526/'

INSERT INTO #Contact_CLM_9924
SELECT CT.IdContact
FROM ContactTag CT
INNER JOIN Configuration_Tags C ON CT.IdTag = C.IdTag
INNER JOIN Contact T ON CT.IdContact = T.IdContact
	AND T.Active = 1
WHERE C.IsCompanySendOnly = 1
	AND C.IsCompany = 1

INSERT INTO #Contact_CLM_9924
SELECT CT.IdContact
FROM ContactTag CT
INNER JOIN Configuration_Tags C ON CT.IdTag = C.IdTag
INNER JOIN Contact T ON CT.IdContact = T.IdContact
	AND T.Active = 1
WHERE C.IsCompanySendOnly = 1
	AND C.IsCompany = 1
	AND IsPredefined = 1
	AND C.AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND C.AccountHierarchy NOT LIKE '526/526/'

UPDATE Configuration_Tags
SET IsPredefined = 1
	,IsCompany = 0
	,IsCompanySendOnly = 0
WHERE IsCompanySendOnly = 1
	AND IsCompany = 1
	AND IsPredefined = 1
	AND AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND AccountHierarchy NOT LIKE '526/526/'

UPDATE Configuration_Tags
SET IsPredefined = 1
	,IsCompany = 0
WHERE IsCompany = 1
	AND IsPredefined = 1
	AND AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND AccountHierarchy NOT LIKE '526/526/'

UPDATE Configuration_Tags
SET IsPredefined = 1
	,IsCompanySendOnly = 0
WHERE IsCompanySendOnly = 1
	AND IsPredefined = 1
	AND AccountHierarchy NOT LIKE '170/165/2/169/170/%'
	AND AccountHierarchy NOT LIKE '526/526/'

UPDATE Configuration_Tags
SET IsCompany = 1
	,IsCompanySendOnly = 0
WHERE IsCompanySendOnly = 1
	AND IsCompany = 1

INSERT INTO ContactChangeLogs (
	IdContact
	,Action
	,Source
	)
SELECT IdContact
	,'update'
	,'manual'
FROM #Contact_CLM_9924
