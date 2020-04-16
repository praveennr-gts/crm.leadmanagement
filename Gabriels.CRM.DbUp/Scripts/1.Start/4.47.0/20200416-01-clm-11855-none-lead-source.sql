IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Contact_ContactTypes
		WHERE IdContactType = 0
		)
BEGIN
	SET IDENTITY_INSERT Contact_ContactTypes ON

	INSERT INTO Contact_ContactTypes (
		IdContactType
		,[Name]
		,LeadType
		,[Key]
		)
	SELECT 0
		,'None'
		,'None'
		,'none'

	SET IDENTITY_INSERT Contact_ContactTypes OFF
END
GO

DECLARE @IdWebsite TABLE (IdWebsite INT)

INSERT INTO @IdWebsite
SELECT DISTINCT IdWebsite
FROM Configuration_Website_ContactTypes

INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,Name
	,Enabled
	)
SELECT a.IdWebsite
	,0
	,'None'
	,1
FROM @IdWebsite a
LEFT JOIN Configuration_Website_ContactTypes b ON a.IdWebsite = b.IdWebsite
	AND b.IdContactType = 0
WHERE b.IdWebsite IS NULL