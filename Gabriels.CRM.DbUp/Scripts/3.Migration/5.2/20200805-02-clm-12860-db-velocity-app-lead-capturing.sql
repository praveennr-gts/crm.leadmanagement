IF NOT EXISTS (
		SELECT 1
		FROM LeadType
		WHERE IdLeadType = 4541
			OR Name = 'Affinity Mobile App'
		)
	INSERT INTO LeadType (
		IdLeadType
		,Name
		,Description
		,[Key]
		)
	SELECT 4541
		,'Affinity Mobile App'
		,'Affinity CMS Mobile App'
		,'affinity-mobile-app'

INSERT INTO Configuration_WebsiteLeadTypes (
	IdWebsite
	,IdLeadType
	,Name
	,[Key]
	,Enabled
	)
SELECT a.Idwebsite
	,4541
	,'Affinity Mobile App'
	,'affinity-mobile-app'
	,1
FROM (
	SELECT DISTINCT IdWebsite
		,4541 AS IdLeadType
	FROM Configuration_WebsiteLeadTypes
	) a
LEFT JOIN Configuration_WebsiteLeadTypes b ON a.IdWebsite = b.IdWebsite
	AND a.IdLeadType = b.IdLeadType
	AND b.IdLeadType = 4541
WHERE b.IdLeadType IS NULL