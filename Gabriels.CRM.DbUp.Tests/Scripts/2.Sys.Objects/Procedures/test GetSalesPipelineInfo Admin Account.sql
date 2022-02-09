USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestDashBoardGetSalesPipelineInfo].[test GetSalesPipelineInfo Agent Account]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;

	EXEC tSQLt.FakeTable @TableName = 'Cache_SalesPipelineInfo'
			,@Identity = 0
			,@Defaults = 1;
			
	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_RefreshSalesPipelineInfo';

	CREATE TABLE [dbo].[Actual] (
		[TotalAmountOfBuyersBudgets] [decimal](14, 2)
		,[TotalRepresentedBuyers] [int]
		,[TotalAmountOfSellersHomePrices] [decimal](14, 2)
		,[TotalRepresentedSellersListings] [int]
		,[TotalAmountOfSellersPocketListingPrices] [decimal](14, 2)
		,[TotalRepresentedSellersPocketListings] [int]
		,[TotalAmountOfPendingHomeSalesForBuyers] [decimal](14, 2)
		,[TotalPendingSalesForBuyers] [int]
		,[TotalAmountOfPendingHomeSalesForSellers] [decimal](14, 2)
		,[TotalPendingSalesForSellers] [int]
		,[TotalAmountOfClosedHomeSalesForBuyers] [decimal](14, 2)
		,[TotalClosedListingsForBuyers] [int]
		,[TotalAmountOfClosedHomeSalesForSellers] [decimal](14, 2)
		,[TotalClosedListingsForSellers] [int]
		,[Commission] [decimal](14, 2)
		)

	CREATE TABLE [dbo].[Expected] (
		[TotalAmountOfBuyersBudgets] [decimal](14, 2)
		,[TotalRepresentedBuyers] [int]
		,[TotalAmountOfSellersHomePrices] [decimal](14, 2)
		,[TotalRepresentedSellersListings] [int]
		,[TotalAmountOfSellersPocketListingPrices] [decimal](14, 2)
		,[TotalRepresentedSellersPocketListings] [int]
		,[TotalAmountOfPendingHomeSalesForBuyers] [decimal](14, 2)
		,[TotalPendingSalesForBuyers] [int]
		,[TotalAmountOfPendingHomeSalesForSellers] [decimal](14, 2)
		,[TotalPendingSalesForSellers] [int]
		,[TotalAmountOfClosedHomeSalesForBuyers] [decimal](14, 2)
		,[TotalClosedListingsForBuyers] [int]
		,[TotalAmountOfClosedHomeSalesForSellers] [decimal](14, 2)
		,[TotalClosedListingsForSellers] [int]
		,[Commission] [decimal](14, 2)
		)

	DECLARE @StartDate DATETIME
		,@EndDate DATETIME

	SET @StartDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()), 0)
	SET @EndDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()) + 1, - 1)

	INSERT INTO Cache_SalesPipelineInfo (
		IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,TotalAmountOfBuyersBudgets
		,TotalRepresentedBuyers
		,TotalAmountOfSellersHomePrices
		,TotalRepresentedSellersListings
		,TotalAmountOfSellersPocketListingPrices
		,TotalRepresentedSellersPocketListings
		,TotalAmountOfPendingHomeSalesForBuyers
		,TotalPendingSalesForBuyers
		,TotalAmountOfPendingHomeSalesForSellers
		,TotalPendingSalesForSellers
		,TotalAmountOfClosedHomeSalesForBuyers
		,TotalClosedListingsForBuyers
		,TotalAmountOfClosedHomeSalesForSellers
		,TotalClosedListingsForSellers
		,Commission
		,DateAdded
		,AccountHierarchy
		)
	SELECT 526
		,''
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
		TotalAmountOfBuyersBudgets
		,TotalRepresentedBuyers
		,TotalAmountOfSellersHomePrices
		,TotalRepresentedSellersListings
		,TotalAmountOfSellersPocketListingPrices
		,TotalRepresentedSellersPocketListings
		,TotalAmountOfPendingHomeSalesForBuyers
		,TotalPendingSalesForBuyers
		,TotalAmountOfPendingHomeSalesForSellers
		,TotalPendingSalesForSellers
		,TotalAmountOfClosedHomeSalesForBuyers
		,TotalClosedListingsForBuyers
		,TotalAmountOfClosedHomeSalesForSellers
		,TotalClosedListingsForSellers
		,Commission
		)
	SELECT TotalAmountOfBuyersBudgets
		,TotalRepresentedBuyers
		,TotalAmountOfSellersHomePrices
		,TotalRepresentedSellersListings
		,TotalAmountOfSellersPocketListingPrices
		,TotalRepresentedSellersPocketListings
		,TotalAmountOfPendingHomeSalesForBuyers
		,TotalPendingSalesForBuyers
		,TotalAmountOfPendingHomeSalesForSellers
		,TotalPendingSalesForSellers
		,TotalAmountOfClosedHomeSalesForBuyers
		,TotalClosedListingsForBuyers
		,TotalAmountOfClosedHomeSalesForSellers
		,TotalClosedListingsForSellers
		,Commission
	FROM Cache_SalesPipelineInfo
	WHERE StartDate = @StartDate
		AND EndDate = @EndDate
		AND IdAgent = ''

	INSERT INTO [Actual]
	EXEC usp_CRM_RefreshSalesPipelineInfo @IdAppUserContext = 36
		,@StartDate = @StartDate
		,@EndDate = @EndDate;

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO