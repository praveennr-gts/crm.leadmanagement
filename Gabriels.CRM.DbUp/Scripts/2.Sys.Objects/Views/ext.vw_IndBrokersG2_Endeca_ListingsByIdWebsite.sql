SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_IndBrokersG2_Endeca_ListingsByIdWebsite]') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite]
AS
	SELECT
		IdWebsite,
		IdListing,
		IdListing_Web
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite];


GO


