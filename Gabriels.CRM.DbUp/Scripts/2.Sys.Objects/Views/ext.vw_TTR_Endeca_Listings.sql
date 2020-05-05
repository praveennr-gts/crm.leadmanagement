SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_TTR_Endeca_Listings') IS NOT NULL
	DROP VIEW [ext].[vw_TTR_Endeca_Listings]
GO

CREATE VIEW [ext].[vw_TTR_Endeca_Listings]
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
		CodeListingType
		,IdMLS
	FROM [ext].[vw_SIRAffG1_Endeca_Listings]

GO


