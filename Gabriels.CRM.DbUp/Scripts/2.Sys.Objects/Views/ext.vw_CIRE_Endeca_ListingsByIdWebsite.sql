SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_CIRE_Endeca_ListingsByIdWebsite') IS NOT NULL
	DROP VIEW [ext].[vw_CIRE_Endeca_ListingsByIdWebsite]
GO

CREATE VIEW [ext].[vw_CIRE_Endeca_ListingsByIdWebsite]
AS
	SELECT		
		IdListing_Web,
		IdListing,
		IdWebsite
	FROM [CRM_AffinityData].[facade].[vw_CIRE_Endeca_ListingsByIdWebsite];


GO


