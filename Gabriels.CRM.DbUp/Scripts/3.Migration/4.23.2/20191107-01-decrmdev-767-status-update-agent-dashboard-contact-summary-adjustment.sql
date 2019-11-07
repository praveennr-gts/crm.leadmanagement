INSERT INTO Configuration_ContactStatus (
	IdWebsite
	,IdContactStatus
	,[Name]
	,[Description]
	,IsCommon
	,[Key]
	)
SELECT DISTINCT 526
	,C1.IdContactStatus
	,C1.[Name]
	,C1.[Description]
	,1
	,C1.[Key]
FROM Configuration_ContactStatus C1
LEFT JOIN Configuration_ContactStatus C2 ON C1.IdContactStatus = C2.IdContactStatus
	AND C2.IdWebsite = 526
WHERE C2.IdWebsite IS NULL
	AND C1.[Description] IN (
		'Closed Lead'
		,'Network'
		,'Business'
		,'Hold'
		)
GO
