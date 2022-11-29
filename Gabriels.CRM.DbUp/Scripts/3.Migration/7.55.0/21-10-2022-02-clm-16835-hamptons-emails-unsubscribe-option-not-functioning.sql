IF OBJECT_ID('tempdb..#Disclaimer') IS NOT NULL
	DROP TABLE #Disclaimer

CREATE TABLE #Disclaimer (
	id INT identity
	,Idwebsite INT
	,Disclaimer VARCHAR(500)
	)
GO

INSERT INTO #Disclaimer (
	IdWebSite
	,Disclaimer
	)
SELECT 605
	,'The Hamptons Real Estate Association'

UNION

SELECT 288
	,'Golden Gate Sotheby''s International Realty'

UNION

SELECT 398
	,'Golden Gate Sotheby''s International Realty'

UNION

SELECT 561
	,'Golden Gate Sotheby''s International Realty'
GO

INSERT INTO Configuration_Disclaimer_IdWebSite (
	IdWebSite
	,Disclaimer
	)
SELECT D.Idwebsite
	,D.Disclaimer
FROM #Disclaimer D
LEFT JOIN Configuration_Disclaimer_IdWebSite A ON A.Idwebsite = D.IdWebSite
WHERE A.Idwebsite IS NULL

GO