IF OBJECT_ID(N'BrokerWebsiteMediaCarousel_Settings', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsiteMediaCarousel_Settings (
		IdWebsite INT
		,AutoActivate BIT DEFAULT(0)
		,FeedListingIds NVARCHAR(MAX)
		,HasNewListingsBeenAdded BIT DEFAULT(0)
		)
END
GO
