INSERT INTO Configuration_BuyerTypes (
	Id
	,IdWebsite
	)
SELECT a.IdContactType
	,a.IdWebsite
FROM Configuration_Website_ContactTypes a
LEFT JOIN Configuration_BuyerTypes b ON a.IdWebsite = b.IdWebsite
	AND a.IdContactType = b.Id
WHERE a.IdContactType IN (
		5
		,11
		,13
		,14
		,15
		)
	AND b.IdWebsite IS NULL