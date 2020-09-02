IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_MyPortfolio_ListingImpression'
			AND COLUMN_NAME = 'IdAccountGroup'
		)
BEGIN
	ALTER TABLE Cache_MyPortfolio_ListingImpression ADD IdAccountGroup INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_MyPortfolio_ListingImpression'
			AND COLUMN_NAME = 'IdWebsite'
		)
BEGIN
	ALTER TABLE Cache_MyPortfolio_ListingImpression ADD IdWebsite INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_MyPortfolio_ListingImpression'
			AND COLUMN_NAME = 'IdListing_Endeca'
		)
BEGIN
	ALTER TABLE Cache_MyPortfolio_ListingImpression ADD IdListing_Endeca VARCHAR(220)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_MyPortfolio_ListingImpression'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE Cache_MyPortfolio_ListingImpression ADD Title VARCHAR(4000)
END
GO

IF OBJECT_ID('Archive_Cache_MyPortfolio_ListingImpression') IS NULL
BEGIN
	CREATE TABLE [dbo].[Archive_Cache_MyPortfolio_ListingImpression] (
		[IdUser] [int]
		,[IdListing] [varchar](50)
		,[ReportDate] [datetime]
		,[DetailPageViewCount] [bigint] NULL
		,[IdAccountGroup] INT
		,[IdWebsite] INT
		,IdListing_Endeca VARCHAR(220)
		,[Title] [varchar](4000) NULL
		) ON [PRIMARY]
END
GO