INSERT INTO Configuration_Tags (
	[Name]
	,IsPredefined
	,IdAccountGroup
	,IdAccount
	,IsCompany
	)
SELECT B.RegionName + '-' + 'RE' AS TagName
	,0
	,526
	,1
	,1
FROM regions B
LEFT JOIN Configuration_Tags A ON Name = B.RegionName + '-' + 'RE'
WHERE B.Idwebsite = 526
	AND A.IDTAG IS NULL
ORDER BY TagName
GO

UPDATE CT
SET ct.[key] = LOWER(dbo.[fn_GenerateSlug]([Name]) + '-' + CONVERT(VARCHAR, CT.IdTag))
FROM Configuration_Tags CT
INNER JOIN regions B ON B.RegionName + '-' + 'RE' = CT.Name
WHERE B.Idwebsite = 526
GO


IF (DB_NAME() = 'CRM')
BEGIN
INSERT INTO Configuration_Region_Zipcode (
	RegionIdWebsite
	,Zipcode
	,RegionName
	)
SELECT NULL
	,Zipcode
	,RegionName
FROM [172.20.4.25].CRM_Dev.dbo.Configuration_Region_Zipcode
END
GO

