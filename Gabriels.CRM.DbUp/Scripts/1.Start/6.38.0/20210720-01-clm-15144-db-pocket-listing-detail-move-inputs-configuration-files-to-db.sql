IF OBJECT_ID('Configuration_ListingEnhancement') IS NULL
BEGIN
	CREATE TABLE dbo.[Configuration_ListingEnhancement] (
		[IdWebsite] INT NOT NULL
		,[Default] [VARCHAR](MAX) NULL
		,[PocketListing] [VARCHAR](MAX) NULL
		,PRIMARY KEY (IdWebsite)
		)
END
GO
		
