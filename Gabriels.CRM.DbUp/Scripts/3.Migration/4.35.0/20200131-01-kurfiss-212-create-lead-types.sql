DECLARE @IdLeadType INT

SELECT @IdLeadType = MAX(IdLeadType) + 1
FROM LeadType

INSERT INTO LeadType (
	IdLeadType
	,[Name]
	,[Description]
	,[Key]
	)
SELECT A.IdLeadType
	,A.[Name]
	,A.[Description]
	,A.[Key]
FROM (
	SELECT @IdLeadType + 1 IdLeadType
		,'List with us' [Name]
		,'List with us' [Description]
		,dbo.fn_GenerateSlug('List with us') [Key]
	
	UNION ALL
	
	SELECT @IdLeadType + 2
		,'Join our team'
		,'Join our team'
		,dbo.fn_GenerateSlug('Join our team')
	) A
LEFT JOIN LeadType B ON A.[Key] = B.[Key]
WHERE B.[Key] IS NULL

INSERT INTO Configuration_WebsiteLeadTypes (
	IdWebsite
	,IdLeadType
	,[Name]
	,[Key]
	,[Enabled]
	)
SELECT 616
	,A.IdLeadType
	,A.[Name]
	,A.[Key]
	,A.[Enabled]
FROM (
	SELECT IdWebsite
		,IdLeadType
		,[Name]
		,[Key]
		,[Enabled]
	FROM Configuration_WebsiteLeadTypes
	WHERE IdWebsite = 0
	
	UNION
	
	SELECT 616
		,IdLeadType
		,[Name]
		,[Key]
		,1
	FROM LeadType
	WHERE [key] = dbo.fn_GenerateSlug('List with us')
	
	UNION
	
	SELECT 616
		,IdLeadType
		,[Name]
		,[Key]
		,1
	FROM LeadType
	WHERE [key] = dbo.fn_GenerateSlug('Join our team')
	) A
LEFT JOIN Configuration_WebsiteLeadTypes B ON B.IdWebsite = 616
	AND B.[Key] = A.[Key]
WHERE B.[Key] IS NULL
GO
