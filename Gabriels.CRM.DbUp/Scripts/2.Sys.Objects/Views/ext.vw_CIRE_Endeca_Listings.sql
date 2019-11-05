SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_CIRE_Endeca_Listings') IS NOT NULL
	DROP VIEW [ext].[vw_CIRE_Endeca_Listings]
GO



CREATE VIEW [ext].[vw_CIRE_Endeca_Listings]
AS

	SELECT
		AddrZip,
		CodeMarketStatus,
		DecodeMarketStatus,
		Price,
		SoldOrRentedDate,
		DateNewGTS,
		SqFeetInterior,
		DataSourceType,
		IdListing,
		CodeListingType,
		IdMLS
	FROM [$CIREEndecaServer$].[$CIREEndecaDBName$].dbo.Endeca_Listings


GO

