SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite]
AS
	SELECT
		IdWebsite,
		IdListing,
		IdListing_Web
	FROM [CRM_AffinityData].[facade].[vw_CityHomes_Endeca_ListingsByIdWebsite];
GO
