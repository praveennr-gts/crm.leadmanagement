SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_IndBrokersG2_Endeca_ListingsByIdWebsite_Custom]') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite_Custom]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite_Custom]
AS
	SELECT		
		IdWebsite,
		IdListing_Web,
		AddrNeighborhood_Custom
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite_Custom];


GO


