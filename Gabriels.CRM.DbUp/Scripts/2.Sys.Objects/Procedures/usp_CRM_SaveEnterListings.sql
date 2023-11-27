SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveEnterListings] @IdAccountGroup [int]
	,@IdAccount [int]
	,@IdListingType [int]
	,@IdListingStatus [int]
	,@IdPropertyType [int]
	,@IdListing [nvarchar] (100)
	,@IdMLS [nvarchar] (100)
	,@IdLanguage [int] = NULL
	,@BuiltYear [nvarchar] (16) = NULL
	,@BuildingName [nvarchar] (50) = NULL
	,@Address [nvarchar] (300)
	,@UnitAptId [nvarchar] (50) = NULL
	,@AddrDisplay [nvarchar] (300) = NULL
	,@AddrCountry [nvarchar] (200)
	,@AddrCity [nvarchar] (200)
	,@AddrState [nvarchar] (200)
	,@AddrZip [nvarchar] (12)
	,@AddrNeighborhood [nvarchar] (200)
	,@Subdivision [nvarchar] (100) = NULL
	,@Price [money]
	,@RealEstateTaxAnnual [money] = NULL
	,@RealEstateTaxMonthly [money] = NULL
	,@ListedPrice [money] = NULL
	,@SoldPrice [money] = NULL
	,@SoldDate [datetime] = NULL
	,@Bedroom [int]
	,@BathsFull [int] = NULL
	,@BathsPartial [int] = NULL
	,@SqFootAveragePrice [money] = NULL
	,@LotAcreage [decimal] (18,4) = NULL
	,@LotSize [nvarchar] (50) = NULL
	,@RoomsTotal [decimal] (18,2) = NULL
	,@AreaDescription [nvarchar] (4000) = NULL
	,@SchoolDistrictId [nvarchar] (50) = NULL
	,@SchoolElementary [nvarchar] (100) = NULL
	,@SchoolHigh [nvarchar] (100) = NULL
	,@SchoolMiddle [nvarchar] (100) = NULL
	,@IdFinancialTimePeriod INT = NULL
	,@ProcessStatus INT = 0
	,@DateCreated DATETIME = NULL
	,@IdRepresentation [int]
	,@AddrCountryIdRegion VARCHAR(300) = NULL
	,@AddrCityIdRegion VARCHAR(300) = NULL
	,@AddrStateIdRegion VARCHAR(300) = NULL
	,@AddrZipIdRegion VARCHAR(300) = NULL
	,@AddrNeighborhoodIdRegion VARCHAR(300) = NULL
	,@EnterListingsAgents EnterListingsAgentsTVP READONLY
	,@EnterListingsOpenHouses EnterListingsOpenHousesTVP READONLY
	,@EnterListingsMultimedia EnterListingsMultimediaTVP READONLY
	,@IdAmenities VARCHAR(MAX) = NULL
	,@IdAppuserContext INT
AS
BEGIN
	--- Specification
	EXEC [usp_CRM_SaveSpecification_EnterListings] @IdAccountGroup = @IdAccountGroup
	,@IdAccount = @IdAccount
	,@IdListingType = @IdListingType
	,@IdListingStatus = @IdListingStatus
	,@IdPropertyType = @IdPropertyType
	,@IdListing = @IdListing
	,@IdMLS = @IdMLS
	,@IdLanguage = @IdLanguage
	,@BuiltYear = @BuiltYear
	,@BuildingName = @BuildingName
	,@Address = @Address
	,@UnitAptId = @UnitAptId
	,@AddrDisplay = @AddrDisplay
	,@AddrCountry = @AddrCountry
	,@AddrCity = @AddrCity
	,@AddrState = @AddrState
	,@AddrZip = @AddrZip
	,@AddrNeighborhood =@AddrNeighborhood
	,@Subdivision = @Subdivision
	,@Price = @Price
	,@RealEstateTaxAnnual = @RealEstateTaxAnnual
	,@RealEstateTaxMonthly = @RealEstateTaxMonthly
	,@ListedPrice = @ListedPrice
	,@SoldPrice = @SoldPrice
	,@SoldDate = @SoldDate
	,@Bedroom = @Bedroom
	,@BathsFull = @BathsFull
	,@BathsPartial = @BathsPartial
	,@SqFootAveragePrice = @SqFootAveragePrice
	,@LotAcreage = @LotAcreage
	,@LotSize = @LotSize
	,@RoomsTotal = @RoomsTotal
	,@AreaDescription = @AreaDescription
	,@SchoolDistrictId = @SchoolDistrictId
	,@SchoolElementary = @SchoolElementary
	,@SchoolHigh = @SchoolHigh
	,@SchoolMiddle = @SchoolMiddle
	,@IdFinancialTimePeriod = @IdFinancialTimePeriod
	,@ProcessStatus = @ProcessStatus
	,@DateCreated = @DateCreated
	,@IdRepresentation = @IdRepresentation
	,@AddrCountryIdRegion = @AddrCountryIdRegion
	,@AddrCityIdRegion = @AddrCityIdRegion
	,@AddrStateIdRegion = @AddrStateIdRegion
	,@AddrZipIdRegion = @AddrZipIdRegion
	,@AddrNeighborhoodIdRegion = @AddrNeighborhoodIdRegion
	,@EnterListingsAgents = @EnterListingsAgents
	,@EnterListingsOpenHouses = @EnterListingsOpenHouses
	,@EnterListingsMultimedia = @EnterListingsMultimedia
	,@IdAmenities = @IdAmenities
	,@IdAppuserContext = @IdAppuserContext
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveEnterListings
	TO [crm]