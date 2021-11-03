SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite_Custom]
AS
	SELECT		
		IdWebsite,
		IdListing_Web,
		AddrNeighborhood_Custom
	FROM [CRM_AffinityData].[facade].[vw_CityHomes_Endeca_ListingsByIdWebsite_Custom];
GO
