SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_SIR_Endeca_ListingsByIdWebsite') IS NOT NULL
	DROP VIEW [ext].[vw_SIR_Endeca_ListingsByIdWebsite]
GO


CREATE VIEW [ext].[vw_SIR_Endeca_ListingsByIdWebsite]
AS

	SELECT
		IdListing_Web,
		IdListing,
		IdWebSite
	FROM [$SIREndecaServer$].[$SIREndecaDBName$].dbo.Endeca_ListingsByIdWebsite
	
GO

