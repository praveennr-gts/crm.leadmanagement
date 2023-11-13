IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'EnterListings_PriceLog'
		)
BEGIN
	CREATE TABLE [dbo].[EnterListings_PriceLog] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[IdListing] [nvarchar](300) NULL
		,[Price] [money] NULL
		,[DateCreated] [datetime] NULL
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_EnterListings_ListingStatus'
		)
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_EnterListings_ListingStatus
			WHERE code IN (
					5
					,6
					,7
					)
			)
	BEGIN
		INSERT INTO [Configuration_EnterListings_ListingStatus] (
			Code
			,Title
			,MarketStatus
			,ListingStatus
			)
		SELECT 5
			,'Listed'
			,0
			,1
		
		UNION ALL
		
		SELECT 6
			,'Open House'
			,0
			,1
		
		UNION ALL
		
		SELECT 7
			,'Price Reduced'
			,0
			,1
	END
END