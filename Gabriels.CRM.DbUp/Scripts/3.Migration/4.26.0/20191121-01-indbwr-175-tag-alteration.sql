DECLARE @IdTag INT
	,@IdAppUser INT
DECLARE @Contacts TABLE (
	IdContact INT
	,IdTag INT
	)

SELECT @IdTag = IdTag
FROM Configuration_Tags
WHERE [Name] = 'Bellaire_Area'

SELECT @IdAppUser = IdAppUser
FROM Appuser
WHERE IdAccountGroup = 598
	AND Email = 'alli@bethwolff.com'

UPDATE CT
SET IsCompanySendOnly = 0
	,IsCompany = 0
	,IsPredefined = 0
	,CT.IdAppUser = @IdAppUser
	,CT.IdAccount = A.IdAccount
	,CT.AccountHierarchy = A.AccountHierarchy
FROM Configuration_Tags CT
INNER JOIN Appuser A ON CT.IdTag = @IdTag
	AND A.IdAppUser = @IdAppUser

INSERT INTO @Contacts (
	IdContact
	,IdTag
	)
SELECT C.IdContact
	,@IdTag
FROM Contact C
INNER JOIN ContactTag T ON C.IdContact = T.IdContact
LEFT JOIN AppUser A ON A.IdRecord = C.IdAgent
	AND A.IdAppUser = @IdAppUser
WHERE C.IdAccountGroup = 598
	AND C.Active = 1
	AND T.IdTag = @IdTag
	AND A.IdRecord IS NULL

SELECT @IdTag = IdTag
FROM Configuration_Tags
WHERE [Name] = 'HCRJ'

SELECT @IdAppUser = IdAppUser
FROM Appuser
WHERE IdAccountGroup = 598
	AND Email = 'lisa@bethwolff.com'

UPDATE CT
SET IsCompanySendOnly = 0
	,IsCompany = 0
	,IsPredefined = 0
	,CT.IdAppUser = @IdAppUser
	,CT.IdAccount = A.IdAccount
	,CT.AccountHierarchy = A.AccountHierarchy
FROM Configuration_Tags CT
INNER JOIN Appuser A ON CT.IdTag = @IdTag
	AND A.IdAppUser = @IdAppUser

INSERT INTO @Contacts (
	IdContact
	,IdTag
	)
SELECT C.IdContact
	,@IdTag
FROM Contact C
INNER JOIN ContactTag T ON C.IdContact = T.IdContact
LEFT JOIN AppUser A ON A.IdRecord = C.IdAgent
	AND A.IdAppUser = @IdAppUser
WHERE C.IdAccountGroup = 598
	AND C.Active = 1
	AND T.IdTag = @IdTag
	AND A.IdRecord IS NULL

SELECT @IdTag = IdTag
FROM Configuration_Tags
WHERE [Name] = 'Lakes of Parkway'

SELECT @IdAppUser = IdAppUser
FROM Appuser
WHERE IdAccountGroup = 598
	AND Email = 'royaarfa@bethwolff.com'

UPDATE CT
SET IsCompanySendOnly = 0
	,IsCompany = 0
	,IsPredefined = 0
	,CT.IdAppUser = @IdAppUser
	,CT.IdAccount = A.IdAccount
	,CT.AccountHierarchy = A.AccountHierarchy
FROM Configuration_Tags CT
INNER JOIN Appuser A ON CT.IdTag = @IdTag
	AND A.IdAppUser = @IdAppUser

INSERT INTO @Contacts (
	IdContact
	,IdTag
	)
SELECT C.IdContact
	,@IdTag
FROM Contact C
INNER JOIN ContactTag T ON C.IdContact = T.IdContact
LEFT JOIN AppUser A ON A.IdRecord = C.IdAgent
	AND A.IdAppUser = @IdAppUser
WHERE C.IdAccountGroup = 598
	AND C.Active = 1
	AND T.IdTag = @IdTag
	AND A.IdRecord IS NULL

SELECT @IdTag = IdTag
FROM Configuration_Tags
WHERE [Name] = 'RanchoBauer'

SELECT @IdAppUser = IdAppUser
FROM Appuser
WHERE IdAccountGroup = 598
	AND Email = 'ursula@bethwolff.com'

UPDATE CT
SET IsCompanySendOnly = 0
	,IsCompany = 0
	,IsPredefined = 0
	,CT.IdAppUser = @IdAppUser
	,CT.IdAccount = A.IdAccount
	,CT.AccountHierarchy = A.AccountHierarchy
FROM Configuration_Tags CT
INNER JOIN Appuser A ON CT.IdTag = @IdTag
	AND A.IdAppUser = @IdAppUser

INSERT INTO @Contacts (
	IdContact
	,IdTag
	)
SELECT C.IdContact
	,@IdTag
FROM Contact C
INNER JOIN ContactTag T ON C.IdContact = T.IdContact
LEFT JOIN AppUser A ON A.IdRecord = C.IdAgent
	AND A.IdAppUser = @IdAppUser
WHERE C.IdAccountGroup = 598
	AND C.Active = 1
	AND T.IdTag = @IdTag
	AND A.IdRecord IS NULL

DELETE CT
FROM ContactTag CT
INNER JOIN @Contacts C ON C.IdContact = CT.IdContact
	AND C.IdTag = CT.IdTag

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
FROM @Contacts
GO
