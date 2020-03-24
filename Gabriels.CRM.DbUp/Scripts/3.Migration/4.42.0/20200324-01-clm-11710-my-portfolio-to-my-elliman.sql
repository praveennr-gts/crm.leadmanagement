DECLARE @IdLeadType INT

SELECT @IdLeadType = MAX(IdLeadType) + 1
FROM LeadType

INSERT INTO LeadType (
	IdLeadType
	,[Name]
	,[Description]
	,[Key]
	)
SELECT A.IdLeadType
	,A.[Name]
	,A.[Description]
	,A.[Key]
FROM (
	SELECT @IdLeadType + 1 IdLeadType
		,'My Elliman Users' [Name]
		,'My Elliman Users' [Description]
		,dbo.fn_GenerateSlug('My Elliman Users') [Key]
	) A
LEFT JOIN LeadType B ON A.[Key] = B.[Key]
WHERE B.[Key] IS NULL

INSERT INTO Configuration_WebsiteLeadTypes (
	IdWebsite
	,IdLeadType
	,[Name]
	,[Key]
	,[Enabled]
	)
SELECT A.IdWebsite
	,A.IdLeadType
	,A.[Name]
	,A.[Key]
	,A.[Enabled]
FROM (
	SELECT 526 IdWebsite
		,IdLeadType
		,[Name]
		,[Key]
		,1 [Enabled]
	FROM LeadType
	WHERE [key] = dbo.fn_GenerateSlug('My Elliman Users')
	) A
LEFT JOIN Configuration_WebsiteLeadTypes B ON B.IdWebsite = 526
	AND B.[Key] = A.[Key]
WHERE B.[Key] IS NULL

INSERT INTO Configuration_MyPortfolioUsers (
	IdWebsite
	,IdLeadType
	)
SELECT A.IdWebsite
	,A.IdLeadType
FROM (
	SELECT 526 IdWebsite
		,IdLeadType
	FROM LeadType
	WHERE [key] = dbo.fn_GenerateSlug('My Elliman Users')
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,IdLeadType
	FROM LeadType
	WHERE [key] = dbo.fn_GenerateSlug('My Portfolio Users')
	) A
LEFT JOIN Configuration_MyPortfolioUsers B ON B.IdWebsite = A.IdWebsite
	AND B.IdLeadType = A.IdLeadType
WHERE B.IdLeadType IS NULL

DELETE
FROM Configuration_WebsiteLeadTypes
WHERE IdWebsite = 526
	AND [key] = dbo.fn_GenerateSlug('My Portfolio Users')

DECLARE @IdLeadType_Old INT

SELECT @IdLeadType = IdLeadType
FROM Configuration_WebsiteLeadTypes
WHERE IdWebsite = 526
	AND [key] = dbo.fn_GenerateSlug('My Elliman Users')

SELECT @IdLeadType_Old = IdLeadType
FROM LeadType
WHERE [key] = dbo.fn_GenerateSlug('My Portfolio Users')

SELECT C.IdContact
INTO #Contacts
FROM Contact C
INNER JOIN Lead L ON C.IdContact = L.IdContact
WHERE C.Active = 1
	AND c.IdAccountGroup = 526
	AND L.IdLeadType = @IdLeadType_Old

UPDATE L
SET L.IdLeadType = @IdLeadType
FROM Contact C
INNER JOIN Lead L ON C.IdContact = L.IdContact
WHERE C.Active = 1
	AND c.IdAccountGroup = 526
	AND L.IdLeadType = @IdLeadType_Old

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
