INSERT INTO Contact_ContactTypes (
	[Name]
	,[Key]
	)
SELECT A.[Name]
	,A.[Key]
FROM (
	SELECT 'Agent/Broker' [Name]
		,dbo.fn_GenerateSlug('Agent/Broker') [Key]
	
	UNION ALL
	
	SELECT 'Buyer' [Name]
		,dbo.fn_GenerateSlug('Buyer') [Key]
	
	UNION ALL
	
	SELECT 'Sphere of Influence' [Name]
		,dbo.fn_GenerateSlug('Sphere of Influence') [Key]
	
	UNION ALL
	
	SELECT 'Vendors/Homes Services' [Name]
		,dbo.fn_GenerateSlug('Vendors/Homes Services') [Key]
	) A
LEFT JOIN Contact_ContactTypes B ON A.[Name] = B.[Name]
WHERE B.[Name] IS NULL

INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,[Name]
	,[Enabled]
	)
SELECT 412
	,CW.IdContactType
	,CW.[Name]
	,1
FROM Contact_ContactTypes CW
LEFT JOIN Configuration_Website_ContactTypes CT ON CW.IdContactType = CT.IdContactType
	AND CT.IdWebsite = 412
WHERE CW.[Name] IN (
		'Agent/Broker'
		,'Buyer'
		,'Sphere of Influence'
		,'Vendors/Homes Services'
		)
	AND CT.IdWebsite IS NULL
GO
