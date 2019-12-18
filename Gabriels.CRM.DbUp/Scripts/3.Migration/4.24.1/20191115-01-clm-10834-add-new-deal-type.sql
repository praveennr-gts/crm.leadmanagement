CREATE TABLE #tmp_DERegionIdwebsites (IdWebsite INT)

INSERT INTO #tmp_DERegionIdwebsites (IdWebsite)
VALUES (510)
	,(512)
	,(527)
	,(591)
	,(593)
	,(594)
	,(595)
	,(611)
	,(612)
	,(526)
GO

CREATE TABLE #tmp_DE_DealType (
	IdDealType INT
	,[NAME] VARCHAR(200)
	)

INSERT INTO #tmp_DE_DealType (
	IdDealType
	,[NAME]
	)
VALUES (
	25
	,'Sales- Both Sides'
	)
	,(
	30
	,'Sales- Listing Side'
	)
	,(
	35
	,'Rentals- Tenant Side'
	)
	,(
	40
	,'Rentals- Landlord Side'
	)
	,(
	45
	,'Rentals- Both Sides'
	)
GO

INSERT INTO Configuration_DealTypes (
	IdDealType
	,IdWebsite
	,[NAME]
	)
SELECT B.IdDealType
	,A.IdWebsite
	,B.[NAME]
FROM #tmp_DERegionIdwebsites A
INNER JOIN #tmp_DE_DealType B ON B.IdDealType IN (
		25
		,30
		,35
		,40
		,45
		)
LEFT JOIN Configuration_DealTypes C ON C.IdDealType = B.IdDealType
	AND C.IdWebsite = A.IdWebsite
WHERE C.IdDealType IS NULL
	AND C.IdWebsite IS NULL
GO