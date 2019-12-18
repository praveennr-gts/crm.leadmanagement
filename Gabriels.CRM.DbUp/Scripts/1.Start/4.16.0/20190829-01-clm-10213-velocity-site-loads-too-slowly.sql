IF NOT EXISTS(Select 1 FROM Sys.tables Where Name='Cache_SalesPipelineInfo')
CREATE TABLE [dbo].[Cache_SalesPipelineInfo](
	[IdWebsite] [int] NULL,
	[IdAgent] [varchar](50) NULL,
	[IdAccountGroup] [int] NULL,
	[IdAccount] [int] NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
	[TotalAmountOfBuyersBudgets] [decimal](14, 2) NULL,
	[TotalRepresentedBuyers] [int] NULL,
	[TotalAmountOfSellersHomePrices] [decimal](14, 2) NULL,
	[TotalRepresentedSellersListings] [int] NULL,
	[TotalAmountOfSellersPocketListingPrices] [decimal](14, 2) NULL,
	[TotalRepresentedSellersPocketListings] [int] NULL,
	[TotalAmountOfPendingHomeSalesForBuyers] [decimal](14, 2) NULL,
	[TotalPendingSalesForBuyers] [int] NULL,
	[TotalAmountOfPendingHomeSalesForSellers] [decimal](14, 2) NULL,
	[TotalPendingSalesForSellers] [int] NULL,
	[TotalAmountOfClosedHomeSalesForBuyers] [decimal](14, 2) NULL,
	[TotalClosedListingsForBuyers] [int] NULL,
	[TotalAmountOfClosedHomeSalesForSellers] [decimal](14, 2) NULL,
	[TotalClosedListingsForSellers] [int] NULL,
	[Commission] [decimal](14, 2) NULL,
	[DateAdded] [datetime] NULL
) 

GO

IF NOT EXISTS(Select 1 FROM Sys.tables Where Name='Cache_RentalsPipelineInfo')
CREATE TABLE [dbo].[Cache_RentalsPipelineInfo](
	[IdWebsite] [int] NULL,
	[IdAgent] [varchar](50) NULL,
	[IdAccountGroup] [int] NULL,
	[IdAccount] [int] NULL,
	[StartDate] [datetime] NULL,
	[EndDate] [datetime] NULL,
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
	[Commission] [decimal](14, 2) NULL,
	[DateAdded] [datetime] NULL
)
