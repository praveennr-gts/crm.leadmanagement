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
		,'537-aux0000001'
		,526
		,537
		,@StartDate
		,@EndDate
		,1599.00
		,26
		,1649.00
		,12
		,123.00
		,14
		,121.00
		,10
		,9.00
		,8
		,12.00
		,3
		,17.00
		,6
		,NULL
		,GETDATE()
		,'526/526/1/2/537'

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
		AND IdAgent = '537-aux0000001'

	INSERT INTO [Actual]
	EXEC usp_CRM_RefreshSalesPipelineInfo @IdAppUserContext = 2828
		,@StartDate = @StartDate
		,@EndDate = @EndDate;

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO