SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG3_Endeca_ListingsMultimedia]
AS
SELECT IdListing
	,FieldName
	,PropertyThumbnail
FROM [CRM_AffinityData].[facade].[vw_IndBrokersG3_Endeca_ListingsMultimedia];
GO