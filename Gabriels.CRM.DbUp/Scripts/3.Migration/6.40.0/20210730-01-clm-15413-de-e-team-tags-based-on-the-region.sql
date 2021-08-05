
INSERT INTO Configuration_Tags (
	[Name]
	,IsPredefined
	,IdAccountGroup
	,IdAccount
	,IsCompany
	,AccountHierarchy
	,Active
	)
SELECT B.RegionName + '-' + 'RE'
	,0
	,c.IdAccountGroup
	,c.IdAccount
	,1
	,c.AccountHierarchy
	,1
FROM Regions B
INNER JOIN Cache_ParentAccounts c ON c.ClientIdWebSite = b.RegionIdWebsite
LEFT JOIN Configuration_Tags A ON [Name] = B.RegionName + '-' + 'RE'
	AND a.IsCompany = 1
WHERE B.Idwebsite = 526
	AND c.IdAccountGroup = 526
	AND IdTag IS NULL
	AND RTRIM(LTRIM(c.AccountName)) IN (
		'New York State'
		,'NewYork City'
		,'NewJersey'
		,'Massachusetts'
		,'Florida'
		,'DE'
		,'Colorado'
		,'Connecticut'
		,'California'
		,'Texas'
		)

UNION ALL

SELECT B.RegionName
	,0
	,c.IdAccountGroup
	,c.IdAccount
	,1
	,c.AccountHierarchy
	,1
FROM Regions B
INNER JOIN Cache_ParentAccounts c ON c.ClientIdWebSite = b.RegionIdWebsite
LEFT JOIN Configuration_Tags A ON [Name] = B.RegionName
	AND a.IsCompany = 1
WHERE B.Idwebsite = 526
	AND c.IdAccountGroup = 526
	AND IdTag IS NULL
	AND RTRIM(LTRIM(c.AccountName)) IN (
		'New York State'
		,'NewYork City'
		,'NewJersey'
		,'Massachusetts'
		,'Florida'
		,'DE'
		,'Colorado'
		,'Connecticut'
		,'California'
		,'Texas'
		)

UNION ALL

SELECT DISTINCT RegionName
	,0
	,526
	,1
	,1
	,'526/526/1'
	,1
FROM Regions a
LEFT JOIN Configuration_Tags b ON A.RegionName = b.[Name]
	AND IsCompany = 1
WHERE b.IdTag IS NULL
	AND RegionName IN (
		'Brooklyn'
		,'Long Island'
		,'Westchester'
		,'Hamptons'
		)

UNION ALL

SELECT DISTINCT RegionName + '-' + 'RE'
	,0
	,526
	,1
	,1
	,'526/526/1'
	,1
FROM Regions a
LEFT JOIN Configuration_Tags b ON A.RegionName + '-' + 'RE' = b.[Name]
	AND IsCompany = 1
WHERE IdTag IS NULL
	AND RegionName IN (
		'Brooklyn'
		,'Long Island'
		,'Westchester'
		,'Hamptons'
		)
GO

UPDATE CT
SET ct.[key] = LOWER(dbo.[fn_GenerateSlug]([Name]) + '-' + CONVERT(VARCHAR, CT.IdTag))
FROM Configuration_Tags CT
INNER JOIN regions B ON B.RegionName + '-' + 'RE' = CT.Name
WHERE B.Idwebsite = 526
	AND CT.IsCompany = 1
	AND CT.IdAccountGroup = 526
	AND CT.IdAppUser IS NULL
GO

UPDATE CT
SET ct.[key] = LOWER(dbo.[fn_GenerateSlug]([Name]) + '-' + CONVERT(VARCHAR, CT.IdTag))
FROM Configuration_Tags CT
INNER JOIN regions B ON B.RegionName = CT.[Name]
WHERE B.Idwebsite = 526
	AND CT.IsCompany = 1
	AND CT.IdAccountGroup = 526
	AND CT.IdAppUser IS NULL
GO

IF (DB_NAME() = 'CRM')
BEGIN
	INSERT INTO Configuration_Region_Zipcode (
		RegionIdWebsite
		,Zipcode
		,RegionName
		)
	SELECT NULL
		,Zipcode
		,RegionName
	FROM [172.20.4.25].CRM_Dev.dbo.Configuration_Region_Zipcode
END
GO

