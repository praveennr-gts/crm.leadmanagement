IF OBJECT_ID(N'#TMP_RegionWebsites_CLM_12249', N'U') IS NULL
BEGIN
	CREATE TABLE #TMP_RegionWebsites_CLM_12249 (
		ParentAccount INT
		,RegioName VARCHAR(300)
		,RegionIdWebsite INT
		)

	INSERT INTO #TMP_RegionWebsites_CLM_12249 (
		ParentAccount
		,RegioName
		,RegionIdWebsite
		)
	VALUES (
		4
		,'New York State'
		,612
		)
		,(
		3
		,'California'
		,512
		)
		,(
		10
		,'Colorado'
		,594
		)
		,(
		9
		,'Connecticut'
		,593
		)
		,(
		1
		,'Douglas Elliman'
		,526
		)
		,(
		2
		,'Florida'
		,510
		)
		,(
		15
		,'Texas'
		,611
		)
		,(
		11
		,'Massachusetts'
		,595
		)
		,(
		7
		,'NewJersey'
		,591
		)
		,(
		12
		,'NewYork City'
		,527
		)
		,(
		83772
		,'Westchester'
		,600
		)
		,(
		83822
		,'Northern New Jersey'
		,607
		)
		,(
		83872
		,'Seattle'
		,617
		)
END
GO

IF OBJECT_ID(N'#TMP_GGSIR_Region_Account_CLM_12249', N'U') IS NULL
BEGIN
	CREATE TABLE #TMP_GGSIR_Region_Account_CLM_12249 (
		IdAccount INT
		,RegionName VARCHAR(300)
		)

	INSERT INTO #TMP_GGSIR_Region_Account_CLM_12249 (
		RegionName
		,IdAccount
		)
	VALUES (
		'Marin'
		,702
		)
		,(
		'Marin'
		,517
		)
		,(
		'Marin'
		,632
		)
		,(
		'Marin'
		,3266
		)
		,(
		'Marin'
		,3927
		)
		,(
		'Marin'
		,3501
		)
		,(
		'Marin'
		,4019
		)
		,(
		'Marin'
		,4381
		)
		,(
		'Marin'
		,4208
		)
		,(
	    'Silicon Valley'
		,3001
		)
		,(
		'Silicon Valley'
		,4297
		)
		,(
		'Silicon Valley'
		,83623
		)
		,(
		'East Bay'
		,932
		)
		,(
		'East Bay'
		,2000
		)
		,(
		'East Bay'
		,82509
		)
		,(
		'East Bay'
		,518
		)
		,(
		'East Bay'
		,689
		)
		,(
		'Silicon Valley'
		,84952
		)
		,(
		'Wine Country'
		,84169
		)
		,(
		'Wine Country'
		,84175
		)
		,(
		'Silicon Valley'
		,85025
		)
		,(
		'Peninsula'
		,85462
		)
		,(
		'Peninsula'
		,85463
		)
		,(
		'Peninsula'
		,85464
		)
END
GO

INSERT INTO Regions (
	RegionName
	,Idwebsite
	)
VALUES (
	'Marin'
	,561
	)
	,(
	'Silicon Valley'
	,561
	)
	,(
	'East Bay'
	,561
	)
	,(
	'Wine Country'
	,561
	)
	,(
	'Peninsula'
	,561
	)
GO

INSERT INTO RegionAccountsLink (
	IdRegion
	,IdAccount
	,IdAccountGroup
	)
SELECT C.IdRegion
	,B.IdAccount
	,B.IdAccountGroup
FROM #TMP_RegionWebsites_CLM_12249 A
INNER JOIN Cache_ParentAccounts B ON A.ParentAccount = B.IdAccount
	AND A.RegionIdwebsite = B.ClientIdWebSite
LEFT JOIN REGIONS C ON A.RegionIdwebsite = C.RegionIdwebsite
LEFT JOIN RegionAccountsLink D ON D.IdAccount = B.IdAccount
	AND C.IdRegion = D.IdRegion
WHERE D.IdAccount IS NULL
	AND D.IdRegion IS NULL
GO

INSERT INTO RegionAccountsLink (
	IdRegion
	,IdAccount
	,IdAccountGroup
	)
SELECT B.IdRegion
	,A.IdAccount
	,10
FROM #TMP_GGSIR_Region_Account_CLM_12249 A
LEFT JOIN Regions B ON A.RegionName = B.RegionName
LEFT JOIN RegionAccountsLink C ON C.IdAccount = A.IdAccount
	AND C.IdRegion = B.IdRegion
WHERE B.Idwebsite = 561
	AND C.IdAccount IS NULL
	AND C.IdRegion IS NULL
GO