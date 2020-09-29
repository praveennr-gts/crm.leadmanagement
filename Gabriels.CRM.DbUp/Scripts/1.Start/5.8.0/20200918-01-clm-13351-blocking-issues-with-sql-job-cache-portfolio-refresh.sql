IF NOT EXISTS(SELECT 1 FROM sys.tables WHERE name='Cache_MyPortfolio_ListingImpression_IN')
BEGIN
	CREATE TABLE [dbo].[Cache_MyPortfolio_ListingImpression_IN](
		[IdUser] [int] NULL,
		[IdListing] [varchar](50) NULL,
		[ReportDate] [datetime] NULL,
		[DetailPageViewCount] [bigint] NULL,
		[IdAccountGroup] [int] NULL,
		[IdWebsite] [int] NULL,
		[Title] [varchar](4000) NULL,
		[IdListing_Endeca] [varchar](220) NULL
	) ON [PRIMARY]

	CREATE NONCLUSTERED INDEX [IDX_ListingImpression_IdUser] ON [dbo].[Cache_MyPortfolio_ListingImpression_IN]
	(
		[IdUser] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

	CREATE NONCLUSTERED INDEX [IX_IdListing_Endeca] ON [dbo].[Cache_MyPortfolio_ListingImpression_IN]
	(
		[IdListing_Endeca] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 100) ON [PRIMARY]
	
END

