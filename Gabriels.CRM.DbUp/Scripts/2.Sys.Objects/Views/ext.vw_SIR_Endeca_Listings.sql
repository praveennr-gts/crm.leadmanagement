SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_SIR_Endeca_Listings]
AS
	SELECT
		IdAccountGroup,
		IdAccount,
		DataSourceType,
		IdListing,
		IdMLS,
		AddrDisplay,
		Address,
		AddrNeighborhood,
		AddrCity,
		AddrCountyPrimary,
		AddrState,
		AddrStateAbbr,
		AddrCountry,
		AddrZip,
		CodeListingType,
		CodePropertyType,
		CodeMarketStatus,
		DecodeMarketStatus,
		DateNewGTS,
		DateNewSource,
		CASE WHEN CodeMarketStatus IN (4,32) THEN NULL ELSE DATEDIFF(dd,ISNULL(DateNewSource, DateNewGTS),GETDATE()) END AS DaysOnMarket,
		Price,
		DollarChangeLatest,
		PriceChangeFlag,
		PriceHistory,
		SqFeetInterior,
		BathsFull,
		Bedroom,
		LotAcreage,
		OpenHouse1Date,
		OpenHouse1Time,
		NameCountryISO3,
		SoldOrRentedDate,
		AreaDescription,
		AdvertiserName
	FROM [CRM_AffinityData].[facade].[vw_SIR_Endeca_Listings];
GO
