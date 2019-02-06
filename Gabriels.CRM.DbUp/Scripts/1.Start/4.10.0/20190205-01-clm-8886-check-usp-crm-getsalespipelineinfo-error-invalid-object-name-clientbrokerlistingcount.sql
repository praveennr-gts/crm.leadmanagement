IF OBJECT_ID('ClientBrokerListingCount') IS NULL
	CREATE TABLE [dbo].[ClientBrokerListingCount] (
		[IdWebsite] [int] NULL
		,[IdAgent] [varchar](50) NULL
		,[SalesListingCount] [int] NULL
		,[RentalListingCount] [int] NULL
		) ON [PRIMARY]
GO

