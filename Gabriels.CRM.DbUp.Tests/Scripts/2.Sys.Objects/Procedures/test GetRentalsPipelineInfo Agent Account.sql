SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [TestDashboardGetRentalsPipelineInfo].[test GetRentalsPipelineInfo Agent Account]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;

	EXEC tSQLt.FakeTable @TableName = 'Cache_RentalsPipelineInfo'
			,@Identity = 0
			,@Defaults = 1;


	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_RefreshRentalsPipelineInfo'

	CREATE TABLE [dbo].[Actual] (
	[TotalAmountOfRentersBudgets] [decimal](14, 2) NULL,
	[TotalRepresentedRenters] [int] NULL,
	[TotalAmountOfLandlordsHomePrices] [decimal](14, 2) NULL,
	[TotalRepresentedLandlordsListings] [int] NULL,
	[TotalAmountOfLandlordsPocketListingPrices] [decimal](14, 2) NULL,
	[TotalRepresentedLandlordsPocketListings] [int] NULL,
	[TotalAmountOfPendingHomeSalesForRenters] [decimal](14, 2) NULL,
	[TotalPendingSalesForRenters] [int] NULL,
	[TotalAmountOfPendingHomeSalesForLandlords] [decimal](14, 2) NULL,
	[TotalPendingSalesForLandlords] [int] NULL,
	[TotalAmountOfClosedHomeSalesForRenters] [decimal](14, 2) NULL,
	[TotalClosedListingsForRenters] [int] NULL,
	[TotalAmountOfClosedHomeSalesForLandlords] [decimal](14, 2) NULL,
	[TotalClosedListingsForLandlords] [int] NULL,
	[Commission] [decimal](14, 2) NULL
	)

	CREATE TABLE [dbo].[Expected] (
	[TotalAmountOfRentersBudgets] [decimal](14, 2) NULL,
	[TotalRepresentedRenters] [int] NULL,
	[TotalAmountOfLandlordsHomePrices] [decimal](14, 2) NULL,
	[TotalRepresentedLandlordsListings] [int] NULL,
	[TotalAmountOfLandlordsPocketListingPrices] [decimal](14, 2) NULL,
	[TotalRepresentedLandlordsPocketListings] [int] NULL,
	[TotalAmountOfPendingHomeSalesForRenters] [decimal](14, 2) NULL,
	[TotalPendingSalesForRenters] [int] NULL,
	[TotalAmountOfPendingHomeSalesForLandlords] [decimal](14, 2) NULL,
	[TotalPendingSalesForLandlords] [int] NULL,
	[TotalAmountOfClosedHomeSalesForRenters] [decimal](14, 2) NULL,
	[TotalClosedListingsForRenters] [int] NULL,
	[TotalAmountOfClosedHomeSalesForLandlords] [decimal](14, 2) NULL,
	[TotalClosedListingsForLandlords] [int] NULL,
	[Commission] [decimal](14, 2) NULL
	)

	DECLARE @StartDate DATETIME
		,@EndDate DATETIME

	SET @StartDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()), 0)
	SET @EndDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()) + 1, - 1)

	INSERT INTO [Cache_RentalsPipelineInfo] (
		[IdWebsite]
		,[IdAgent]
      ,[IdAccountGroup]
      ,[IdAccount]
      ,[StartDate]
      ,[EndDate]
      ,[TotalAmountOfRentersBudgets]
      ,[TotalRepresentedRenters]
      ,[TotalAmountOfLandlordsHomePrices]
      ,[TotalRepresentedLandlordsListings]
      ,[TotalAmountOfLandlordsPocketListingPrices]
      ,[TotalRepresentedLandlordsPocketListings]
      ,[TotalAmountOfPendingHomeSalesForRenters]
      ,[TotalPendingSalesForRenters]
      ,[TotalAmountOfPendingHomeSalesForLandlords]
      ,[TotalPendingSalesForLandlords]
      ,[TotalAmountOfClosedHomeSalesForRenters]
      ,[TotalClosedListingsForRenters]
      ,[TotalAmountOfClosedHomeSalesForLandlords]
      ,[TotalClosedListingsForLandlords]
      ,[Commission]
      ,[DateAdded]
      ,[AccountHierarchy]
		)
	SELECT 526
		,'537-aux0000001'
		,526
		,1
		,@StartDate
		,@EndDate
		,159943.00
		,263
		,16493.00
		,1232
		,123343.00
		,141
		,121877.00
		,101
		,94321.00
		,81
		,128662.00
		,32
		,17963.00
		,106
		,NULL
		,GETDATE()
		,'526/526/1'

		INSERT INTO Expected (
		[TotalAmountOfRentersBudgets]
      ,[TotalRepresentedRenters]
      ,[TotalAmountOfLandlordsHomePrices]
      ,[TotalRepresentedLandlordsListings]
      ,[TotalAmountOfLandlordsPocketListingPrices]
      ,[TotalRepresentedLandlordsPocketListings]
      ,[TotalAmountOfPendingHomeSalesForRenters]
      ,[TotalPendingSalesForRenters]
      ,[TotalAmountOfPendingHomeSalesForLandlords]
      ,[TotalPendingSalesForLandlords]
      ,[TotalAmountOfClosedHomeSalesForRenters]
      ,[TotalClosedListingsForRenters]
      ,[TotalAmountOfClosedHomeSalesForLandlords]
      ,[TotalClosedListingsForLandlords]
      ,[Commission]
		)
	SELECT 159943.00
		,263
		,16493.00
		,1232
		,123343.00
		,141
		,121877.00
		,101
		,94321.00
		,81
		,128662.00
		,32
		,17963.00
		,106
		,NULL

		EXEC usp_CRM_GetRentalsPipelineInfo @IdAppUserContext = 36
		,@StartDate = @StartDate
		,@EndDate = @EndDate;

	INSERT INTO [Actual] (
		[TotalAmountOfRentersBudgets]
      ,[TotalRepresentedRenters]
      ,[TotalAmountOfLandlordsHomePrices]
      ,[TotalRepresentedLandlordsListings]
      ,[TotalAmountOfLandlordsPocketListingPrices]
      ,[TotalRepresentedLandlordsPocketListings]
      ,[TotalAmountOfPendingHomeSalesForRenters]
      ,[TotalPendingSalesForRenters]
      ,[TotalAmountOfPendingHomeSalesForLandlords]
      ,[TotalPendingSalesForLandlords]
      ,[TotalAmountOfClosedHomeSalesForRenters]
      ,[TotalClosedListingsForRenters]
      ,[TotalAmountOfClosedHomeSalesForLandlords]
      ,[TotalClosedListingsForLandlords]
      ,[Commission]
		)
	SELECT [TotalAmountOfRentersBudgets]
      ,[TotalRepresentedRenters]
      ,[TotalAmountOfLandlordsHomePrices]
      ,[TotalRepresentedLandlordsListings]
      ,[TotalAmountOfLandlordsPocketListingPrices]
      ,[TotalRepresentedLandlordsPocketListings]
      ,[TotalAmountOfPendingHomeSalesForRenters]
      ,[TotalPendingSalesForRenters]
      ,[TotalAmountOfPendingHomeSalesForLandlords]
      ,[TotalPendingSalesForLandlords]
      ,[TotalAmountOfClosedHomeSalesForRenters]
      ,[TotalClosedListingsForRenters]
      ,[TotalAmountOfClosedHomeSalesForLandlords]
      ,[TotalClosedListingsForLandlords]
      ,[Commission]
	FROM [Cache_RentalsPipelineInfo]
	WHERE StartDate = @StartDate
		AND EndDate = @EndDate
		AND IdAgent = '537-aux0000001'
	

	  --ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END
GO