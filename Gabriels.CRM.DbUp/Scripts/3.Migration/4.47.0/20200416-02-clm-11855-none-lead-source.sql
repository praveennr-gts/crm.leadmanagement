Delete FROM Configuration_Website_ContactTypes WHERE IdContactType=0

GO

Delete FROM Contact_ContactTypes WHERE IdContactType=0

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM LeadType
		WHERE IdLeadType = 0
		)
Insert Into LeadType(IdLeadType,Name,Description,[key])
Select 0,'None','None','none'

GO

DECLARE @IdWebsite TABLE (IdWebsite INT)

INSERT INTO @IdWebsite
SELECT DISTINCT IdWebsite
FROM Configuration_WebsiteLeadTypes

INSERT INTO Configuration_WebsiteLeadTypes (
	IdWebsite
	,IdLeadType
	,Name
	,Enabled
	,[key]
	)
SELECT a.IdWebsite
	,0
	,'None'
	,1
	,'none'
FROM @IdWebsite a
LEFT JOIN Configuration_WebsiteLeadTypes b ON a.IdWebsite = b.IdWebsite
	AND b.IdLeadType = 0
WHERE b.IdWebsite IS NULL
