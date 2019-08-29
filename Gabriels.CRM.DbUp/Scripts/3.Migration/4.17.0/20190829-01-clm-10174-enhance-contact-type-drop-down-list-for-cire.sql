DECLARE @Table TABLE (
	IdContactType INT
	,[Name] VARCHAR(200)
	,LeadType VARCHAR(200)
	,[Key] VARCHAR(200)
	)

INSERT INTO Contact_ContactTypes (
	[Name]
	,[Key]
	)
OUTPUT inserted.*
INTO @Table
SELECT A.[Name]
	,A.[Key]
FROM (
	SELECT 'Client' [Name]
		,'client' [Key]
	
	UNION ALL
	
	SELECT 'Legal Services' [Name]
		,dbo.fn_GenerateSlug('Legal Services') [Key]
	
	UNION ALL
	
	SELECT 'Mortgage Services' [Name]
		,dbo.fn_GenerateSlug('Mortgage Services') [Key]
	
	UNION ALL
	
	SELECT 'Title Services' [Name]
		,dbo.fn_GenerateSlug('Title Services') [Key]
	
	UNION ALL
	
	SELECT 'Vendor' [Name]
		,dbo.fn_GenerateSlug('Vendor') [Key]
	) A
LEFT JOIN Contact_ContactTypes CT ON CT.[Key] = A.[Key]
WHERE CT.[Key] IS NULL

INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,[Name]
	,[Enabled]
	)
SELECT A.IdWebsite
	,A.IdContactType
	,A.[Name]
	,A.[Enabled]
FROM (
	SELECT 170 IdWebsite
		,IdContactType
		,[Name]
		,0 [Enabled]
	FROM Contact_ContactTypes
	WHERE [Key] IN ('account-company')
	
	UNION ALL
	
	SELECT 170 IdWebsite
		,IdContactType
		,[Name]
		,1 [Enabled]
	FROM @Table
	) A
LEFT JOIN Configuration_Website_ContactTypes CT ON A.IdWebsite = CT.IdWebsite
	AND A.IdContactType = CT.IdContactType
WHERE CT.IdContactType IS NULL
GO
