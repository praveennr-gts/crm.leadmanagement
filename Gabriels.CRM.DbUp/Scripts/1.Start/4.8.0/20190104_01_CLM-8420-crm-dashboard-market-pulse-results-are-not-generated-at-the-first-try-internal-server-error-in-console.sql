IF OBJECT_ID('ListingDetails_MarketPulse') IS NOT NULL
	DROP TABLE ListingDetails_MarketPulse
GO

CREATE TABLE dbo.ListingDetails_MarketPulse (
	Idlisting VARCHAR(50) NOT NULL
	,IdWebsite INT NOT NULL
	,Zipcode VARCHAR(20) NOT NULL
	,CodeListingType CHAR(1) NOT NULL
	,CodeMarketStatus INT NOT NULL
	,DecodeMarketStatus VARCHAR(50) NOT NULL
	,Price DECIMAL(24, 2)
	,SoldDate DATETIME
	,LoadDate DATETIME
	,SquareFeet INT
	,ListingAgents VARCHAR(200)
	,DataSourceType INT
	,AdminGroupId INT NOT NULL
	)
GO

CREATE CLUSTERED INDEX IX_ListingDetails_MarketPulse ON dbo.ListingDetails_MarketPulse (
	IdWebsite
	,Zipcode
	)
GO