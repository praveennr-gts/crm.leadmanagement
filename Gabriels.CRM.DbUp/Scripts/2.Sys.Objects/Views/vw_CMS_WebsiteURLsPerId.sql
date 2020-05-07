SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_CMS_WebsiteURLsPerId') IS NOT NULL
	DROP VIEW [vw_CMS_WebsiteURLsPerId]
GO

CREATE VIEW [dbo].[vw_CMS_WebsiteURLsPerId]
AS
SELECT Id
	,IdWebsite
	,WebsiteUrl
	,IsDefault
	,WebSiteMobileUrl --, WebsiteImagesUrl,WebsiteStaticUrl  
FROM [ext].[vw_CMS_WebsiteURLsPerId]
WHERE IDWebsite NOT IN (
		288
		,395
		,398
		)

UNION ALL

SELECT 5000
	,288
	,'www.goldengatesir.com'
	,1
	,NULL

UNION ALL

SELECT 5000
	,395
	,'www.goldengatesir.com'
	,1
	,NULL

UNION ALL

SELECT 5000
	,398
	,'www.goldengatesir.com'
	,1
	,NULL
GO