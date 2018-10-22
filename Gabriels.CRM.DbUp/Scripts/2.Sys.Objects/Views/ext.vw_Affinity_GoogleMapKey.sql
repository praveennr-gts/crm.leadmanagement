SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_Affinity_GoogleMapKey') IS NOT NULL
	DROP VIEW [ext].vw_Affinity_GoogleMapKey
GO

CREATE VIEW [ext].[vw_Affinity_GoogleMapKey]
AS
SELECT IdWebsite
	,NAME
	,Value
FROM [$CMSDBServer$].$CMSDBName$.dbo.CMS_CustomSiteVariables
WHERE NAME = 'GoogleMapKey'
GO

