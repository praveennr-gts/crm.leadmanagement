DECLARE @IdContactType INT

SET @IdContactType = (SELECT IdContactType FROM Contact_ContactTypes WHERE Name = 'undefined')

;WITH CTE
AS
(
SELECT DISTINCT IdWebsite
FROM Configuration_Website_ContactTypes 
WHERE IdWebsite <> 0
)
, CTE2
AS
(
SELECT * FROM Configuration_Website_ContactTypes
WHERE Name = 'undefined'
)

SELECT a.IdWebsite,@IdContactType as IdContactType,'undefined' as [Name], 1 as [Enabled]  
INTO #WebsiteContactTypes FROM CTE a
LEFT JOIN CTE2 b
ON a.IdWebsite = b.IdWebsite
WHERE b.IdWebsite IS NULL
GO

INSERT INTO Configuration_Website_ContactTypes(IdWebsite,IdContactType,[Name],[Enabled])
SELECT DISTINCT IdWebsite,IdContactType,[Name],Enabled FROM #WebsiteContactTypes
GO