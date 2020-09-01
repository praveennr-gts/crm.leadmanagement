IF NOT EXISTS (
		SELECT 1
		FROM LeadType
		WHERE IdLeadType = 4542
			OR Name = 'Contact Upload'
		)
	INSERT INTO LeadType (
		IdLeadType
		,Name
		,Description
		,[Key]
		)
	SELECT 4542
		,'Contact Upload'
		,'Contact Upload'
		,'contact-upload'

INSERT INTO Configuration_WebsiteLeadTypes (
	IdWebsite
	,IdLeadType
	,Name
	,[Key]
	,Enabled
	)
SELECT a.Idwebsite
	,4542
	,'Contact Upload'
	,'contact-upload'
	,1
FROM (
	SELECT DISTINCT IdWebsite
		,4542 AS IdLeadType
	FROM Configuration_WebsiteLeadTypes
	) a
LEFT JOIN Configuration_WebsiteLeadTypes b ON a.IdWebsite = b.IdWebsite
	AND a.IdLeadType = b.IdLeadType
	AND b.IdLeadType = 4542
WHERE b.IdLeadType IS NULL

DECLARE @IdContactType INT

Select @IdContactType = IdContactType
FROM Contact_ContactTypes
		WHERE Name='Undefined'


INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,Name
	,Enabled
	)
Select a.IdWebsite,@IdContactType,'Undefined',1 FROM
(SELECT Distinct IdWebsite
FROM Configuration_Website_ContactTypes) a
LEFT JOIN Configuration_Website_ContactTypes b
ON a.IdWebsite=b.IdWebsite AND b.IdContactType=@IdContactType
WHERE b.IdWebsite IS NULL