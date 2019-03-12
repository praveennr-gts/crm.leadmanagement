INSERT INTO Configuration_Website_Listing_CustomFilters (
	IdAccountGroup
	,IdAccount
	,IdFilter
	)
SELECT 0
	,0
	,a.IdFilter
FROM Listing_CustomFilter a
LEFT JOIN Configuration_Website_Listing_CustomFilters b ON a.IdFilter = b.IdFilter
	AND b.IdAccountGroup = 0
	AND b.IdAccount = 0
WHERE a.NAME IN (
		'Open Houses (+2 days)'
		,'New Listings (last 7 days)'
		,'Price Changes (last 60 days)'
		)
	AND b.IdFilter IS NULL

GO

INSERT INTO Configuration_Website_Listing_CustomFilters (
	IdAccountGroup
	,IdAccount
	,IdFilter
	)
SELECT 10
	,83246
	,a.IdFilter
FROM Listing_CustomFilter a
LEFT JOIN Configuration_Website_Listing_CustomFilters b ON a.IdFilter = b.IdFilter
	AND b.IdAccountGroup = 10
	AND b.IdAccount = 83246
WHERE a.NAME IN (
		'Open Houses (+2 days)'
		,'New Listings (last 7 days)'
		,'Price Changes (last 60 days)'
		,'Open Houses (Weekend)'
		)
	AND b.IdFilter IS NULL