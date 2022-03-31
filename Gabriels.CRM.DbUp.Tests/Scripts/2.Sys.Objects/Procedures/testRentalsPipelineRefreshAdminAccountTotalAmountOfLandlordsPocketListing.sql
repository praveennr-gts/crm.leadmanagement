USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestDashBoardRentalsPipelineRefresh].[test Rentals Pipeline Refresh Admin Account TotalAmountOfLandlordsPocketListing]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;
		
	
	EXEC tSQLt.FakeTable @TableName = 'Listing_PocketListing'
		,@Identity = 1
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'Cache_RentalsPipelineInfo'
		,@Identity = 0
		,@Defaults = 0;
		
	EXEC tSQLt.FakeTable @TableName = 'Contact'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Lead'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'ContactTypes'
		,@Identity = 0
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'RenterPreference'
		,@Identity = 0
		,@Defaults = 0;

	DECLARE @IdAgent NVARCHAR(50) = ''
		,@IdAccount INT = 1
		,@IdAccountGroup INT = 526
		,@IdContactStatus INT = 10
		,@AccountHierarchy NVARCHAR(50) = '526/526/1'
		,@TotalAmountOfRentersBudgets DECIMAL(14, 2) = 0.00
		,@TotalRepresentedRenters INT = 0
		,@TotalAmountOfLandlordsHomePrices DECIMAL(14, 2) = 0.00
		,@TotalRepresentedLandlordsListings INT = 0
		,@TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2) = 0.00
		,@TotalRepresentedLandlordsPocketListings INT = 0
		,@TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2) = 0.00
		,@TotalPendingSalesForRenters INT = 0
		,@TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2) = 0.00
		,@TotalPendingSalesForLandlords INT = 0
		,@TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2) = 0.00
		,@TotalClosedListingsForRenters INT = 0
		,@TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2) = 0.00
		,@TotalClosedListingsForLandlords INT = 0
		,@Commission DECIMAL(14, 2) = 0.00
		,@TotalLandlordsWithListings INT = 0


	SET IDENTITY_INSERT Listing_PocketListing ON;

	INSERT INTO Listing_PocketListing (
		IdPocketListing
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,Active
		,AccountHierarchy
		,ListingInfo
		)
	SELECT 1
		,@IdAccountGroup
		,@IdAccount
		,@IdAgent
		,1
		,@AccountHierarchy
		,'{"AddrDisplay":"1130 Brightwater Court, Brooklyn, NY, United States","CommentsLong":"Beautiful terrace looking the ocean apartment - all amenities come get it","IdWeb":"4443321","Channel":"119604|Rentals","DataSourceType":"119212|Broker Listings","Price":"500000","SqFeetInterior":"1200","BathsFull":"1","PropertyType":"114612|Single Family Home","LifeStyle":"119368|Metropolitan","PricePer":"","Bedroom":"1","BathsPartial":"0","_propertyAddress":"1130 Brightwater Court, Brooklyn, NY, United States","Address":"1130 Brightwater Ct","AddrNeighborhoodPrimary":"Brighton Beach","AddrNeighborhood":"Brighton Beach","AddrCity":"Brooklyn","AddrState":"New York","AddrStateAbbr":"NY","AddrCounty":"Kings County","AddrCountry":"United States","AddrZip":"11235","Latitude":"40.5758229","Longitude":"-73.96039380000002","_propertyCoordinates":"40.5758229, -73.96039380000002","IdFileType":"1000","Photos":"https://s3.amazonaws.com/xcelerate.listings/[1425fc18-f833-4528-aaec-ff9ad9aa3af4]017.JPG^https://s3.amazonaws.com/xcelerate.listings/[9fa7542b-18d9-47db-b61e-c993b1126e1b]176.JPG"}'
	
	UNION
	
	SELECT 2
		,@IdAccountGroup
		,@IdAccount
		,@IdAgent
		,1
		,@AccountHierarchy
		,'{"AddrDisplay":"Brighton Beach, Brooklyn, NY, United States","CommentsLong":"nice apartment on the beach...","IdWeb":"","Channel":"119604|Rentals","DataSourceType":"","Price":"600000","SqFeetInterior":"1250","BathsFull":"1","PropertyType":"114612|Single Family Home","LifeStyle":"119368|Metropolitan","PricePer":"","Bedroom":"2","BathsPartial":"1","Address":"35 seacoast terrace","AddrNeighborhood":"Brighton Beach","AddrCity":"Brooklyn","AddrState":"New York","AddrCounty":"Kings County","AddrZip":"","AddrCountry":"United States","_propertyAddress":"Brighton Beach, Brooklyn, NY, United States","AddrStateAbbr":"NY","AddrNeighborhoodPrimary":"Brighton Beach","Latitude":"40.57556073203951","Longitude":"-73.95776822485345","_propertyCoordinates":"40.57556073203951, -73.95776822485345","IdFileType":"1000","Photos":"https://s3.amazonaws.com/xcelerate.listings/[03fe6fbc-8746-4a61-a6cc-67b66bd9387e]031.JPG"}'

	SET IDENTITY_INSERT Listing_PocketListing OFF;

	
	CREATE TABLE [dbo].[Actual] (
		[IdWebsite] INT
		,[IdAgent] VARCHAR(50)
		,[IdAccountGroup] INT
		,[IdAccount] INT
		,[StartDate] DATETIME
		,[EndDate] DATETIME
		,[TotalAmountOfRentersBudgets] DECIMAL(14, 2)
		,TotalRepresentedRenters INT
		,TotalAmountOfLandlordsHomePrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsListings INT
		,TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsPocketListings INT
		,TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2)
		,TotalPendingSalesForRenters INT
		,TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2)
		,TotalPendingSalesForLandlords INT
		,TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2)
		,TotalClosedListingsForRenters INT
		,TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2)
		,TotalClosedListingsForLandlords INT
		,Commission DECIMAL(14, 2)
		,[AccountHierarchy] NVARCHAR(800)
		,TotalLandlordsWithListings INT
		)

	CREATE TABLE [dbo].[Expected] (
		[IdWebsite] INT
		,[IdAgent] VARCHAR(50)
		,[IdAccountGroup] INT
		,[IdAccount] INT
		,[StartDate] DATETIME
		,[EndDate] DATETIME
		,TotalAmountOfRentersBudgets DECIMAL(14, 2)
		,TotalRepresentedRenters INT
		,TotalAmountOfLandlordsHomePrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsListings INT
		,TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsPocketListings INT
		,TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2)
		,TotalPendingSalesForRenters INT
		,TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2)
		,TotalPendingSalesForLandlords INT
		,TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2)
		,TotalClosedListingsForRenters INT
		,TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2)
		,TotalClosedListingsForLandlords INT
		,Commission DECIMAL(14, 2)
		,[AccountHierarchy] NVARCHAR(800)
		,TotalLandlordsWithListings INT
		)

	DECLARE @StartDate DATETIME
		,@EndDate DATETIME

	SET @StartDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()), 0)
	SET @EndDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()) + 1, - 1)
	
	SELECT @TotalAmountOfLandlordsPocketListingPrices = SUM(Convert(DECIMAL, ISNULL(dbo.[udf_CRM_GetExtraInfoKeyValue_Price](ListingInfo, 'Price'), 0)))
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			)
		AND Active = 1
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119604|Rentals'
		AND IdAgent = @IdAgent

	SELECT @TotalRepresentedLandlordsPocketListings = Count(*)
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			)
		AND Active = 1
		AND IdAgent = @IdAgent
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119604|Rentals'

	INSERT INTO Expected (
		IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,TotalAmountOfRentersBudgets
		,TotalRepresentedRenters
		,TotalAmountOfLandlordsHomePrices
		,TotalRepresentedLandlordsListings
		,TotalAmountOfLandlordsPocketListingPrices
		,TotalRepresentedLandlordsPocketListings
		,TotalAmountOfPendingHomeSalesForRenters
		,TotalPendingSalesForRenters
		,TotalAmountOfPendingHomeSalesForLandlords
		,TotalPendingSalesForLandlords
		,TotalAmountOfClosedHomeSalesForRenters
		,TotalClosedListingsForRenters
		,TotalAmountOfClosedHomeSalesForLandlords
		,TotalClosedListingsForLandlords
		,Commission
		,AccountHierarchy
		,TotalLandlordsWithListings
		)
	SELECT 526
		,@IdAgent
		,@IdAccountGroup
		,@IdAccount
		,@StartDate
		,@EndDate
		,@TotalAmountOfRentersBudgets
		,@TotalRepresentedRenters
		,@TotalAmountOfLandlordsHomePrices
		,@TotalRepresentedLandlordsListings
		,@TotalAmountOfLandlordsPocketListingPrices
		,@TotalRepresentedLandlordsPocketListings
		,@TotalAmountOfPendingHomeSalesForRenters
		,@TotalPendingSalesForRenters
		,@TotalAmountOfPendingHomeSalesForLandlords
		,@TotalPendingSalesForLandlords
		,@TotalAmountOfClosedHomeSalesForRenters
		,@TotalClosedListingsForRenters
		,@TotalAmountOfClosedHomeSalesForLandlords
		,@TotalClosedListingsForLandlords
		,@Commission
		,@AccountHierarchy
		,@TotalLandlordsWithListings

	EXEC usp_CRM_RefreshRentalsPipelineInfo @IdAppUserContext = 36
		,@StartDate = @StartDate
		,@EndDate = @EndDate;

	INSERT INTO Actual (
		IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,TotalAmountOfRentersBudgets
		,TotalRepresentedRenters
		,TotalAmountOfLandlordsHomePrices
		,TotalRepresentedLandlordsListings
		,TotalAmountOfLandlordsPocketListingPrices
		,TotalRepresentedLandlordsPocketListings
		,TotalAmountOfPendingHomeSalesForRenters
		,TotalPendingSalesForRenters
		,TotalAmountOfPendingHomeSalesForLandlords
		,TotalPendingSalesForLandlords
		,TotalAmountOfClosedHomeSalesForRenters
		,TotalClosedListingsForRenters
		,TotalAmountOfClosedHomeSalesForLandlords
		,TotalClosedListingsForLandlords
		,Commission
		,AccountHierarchy
		,TotalLandlordsWithListings
		)
	SELECT IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,ISNULL(TotalAmountOfRentersBudgets,0.00)
		,ISNULL(TotalRepresentedRenters,0)
		,ISNULL(TotalAmountOfLandlordsHomePrices,0.00)
		,ISNULL(TotalRepresentedLandlordsListings,0)
		,ISNULL(TotalAmountOfLandlordsPocketListingPrices,0.00)
		,ISNULL(TotalRepresentedLandlordsPocketListings,0)
		,ISNULL(TotalAmountOfPendingHomeSalesForRenters,0.00)
		,ISNULL(TotalPendingSalesForRenters,0)
		,ISNULL(TotalAmountOfPendingHomeSalesForLandlords,0.00)
		,ISNULL(TotalPendingSalesForLandlords,0)
		,ISNULL(TotalAmountOfClosedHomeSalesForRenters,0.00)
		,ISNULL(TotalClosedListingsForRenters,0)
		,ISNULL(TotalAmountOfClosedHomeSalesForLandlords,0.00)
		,ISNULL(TotalClosedListingsForLandlords,0)
		,ISNULL(Commission,0.00)
		,AccountHierarchy
		,ISNULL(TotalLandlordsWithListings,0)
	FROM Cache_RentalsPipelineInfo
	WHERE StartDate = @StartDate
		AND EndDate = @EndDate
		AND IdAgent = @IdAgent

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO