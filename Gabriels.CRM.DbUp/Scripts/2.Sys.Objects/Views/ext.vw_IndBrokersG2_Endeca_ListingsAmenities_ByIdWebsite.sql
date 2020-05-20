SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_IndBrokersG2_Endeca_ListingsAmenities_ByIdWebsite]') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsAmenities_ByIdWebsite]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsAmenities_ByIdWebsite]
AS
	SELECT		
		IdListing_Web,		
		Value
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_ListingsAmenities_ByIdWebsite];


GO


