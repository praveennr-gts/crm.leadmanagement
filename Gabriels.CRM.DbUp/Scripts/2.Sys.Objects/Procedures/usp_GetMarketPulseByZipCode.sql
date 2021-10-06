SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetMarketPulseByZipCode] @IdWebsite INT
	,@Zipcode VARCHAR(24)
	,@IdAppUserContext INT = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@BuyerNeeds INT
		,@ActiveListings INT
		,@ClosedSales INT
		,@AverageTimeOnMarket INT
		,@AverageSoldPrice DECIMAL(24, 2)
		,@PendingSales INT
		,@AveragePricePerSquareFoot DECIMAL(24, 2)
		,@IdAgent VARCHAR(30) = NULL
		,@BrokerListings INT
		,@PocketListings INT
		,@PocketIdAgent VARCHAR(50) = NULL
		,@SquareFeetAvailableListings INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
	FROM Configuration_Feature a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdWebsite = @IdWebsite

	SELECT @IdWebsite = b.ClientIdWebSite
	FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext
		AND a.Active = 'Y'
		
	SELECT @IdAgent = Convert(VARCHAR, @IdWebsite) + '-a-' + IdAgent
		,@PocketIdAgent = IdAgent
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext
		AND RecordType = 2

	SELECT @BuyerNeeds = Count(a.Idcontact)
	FROM contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN ListingDetails_MarketPulse d ON c.IdRecord = d.Idlisting
	WHERE (
			b.Idwebsite = @Idwebsite
			OR b.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND d.ZipCode = @Zipcode
		AND a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND d.CodeListingType= 'S'

	SELECT @ActiveListings = Count(*)
	FROM ListingDetails_MarketPulse MP
	WHERE (
			MP.Idwebsite = @Idwebsite
			OR MP.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND ZipCode = @Zipcode
		AND CodeMarketStatus NOT IN (
			4
			,32
			)
		AND MP.CodeListingType= 'S'

	SELECT @ClosedSales = Count(*)
	FROM Deal a WITH (NOLOCK)
	INNER JOIN ListingDetails_MarketPulse b WITH (NOLOCK) ON a.IdListing = b.Idlisting
	WHERE (
			b.Idwebsite = @Idwebsite
			OR b.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND b.ZipCode = @Zipcode
		AND a.IdDealStatus = 20
		AND b.CodeListingType= 'S'

	SELECT @PendingSales = Count(*)
	FROM ListingDetails_MarketPulse MP
	WHERE (
			MP.Idwebsite = @Idwebsite
			OR MP.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND ZipCode = @Zipcode
		AND CodeMarketStatus = 16
		AND MP.CodeListingType= 'S'

	SELECT @AverageTimeOnMarket = AVG(ISNULL(datediff(d, LoadDate, SoldDate), 0))
		,@AverageSoldPrice = Avg(ISNULL(Price, 0))
	FROM ListingDetails_MarketPulse MP
	WHERE (
			MP.Idwebsite = @Idwebsite
			OR MP.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND ZipCode = @Zipcode
		AND CodeMarketStatus = 4
		AND SoldDate <> '1900-01-01 00:00:00.000'
		AND LoadDate <> '1900-01-01 00:00:00.000'
		AND LoadDate < SoldDate
		AND MP.CodeListingType= 'S'

	SELECT @AveragePricePerSquareFoot = avg(SquareFeet)
		,@SquareFeetAvailableListings = count(Idlisting)
	FROM ListingDetails_MarketPulse MP
	WHERE (
			MP.Idwebsite = @Idwebsite
			OR MP.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND ZipCode = @Zipcode
		AND SquareFeet > 0
		AND CodePropertyType NOT IN (
			SELECT IdPropertyType
			FROM Configuration_PropertyType
			WHERE [Name] LIKE '%land%'
			)
		AND MP.CodeListingType= 'S'

	SELECT @BrokerListings = Count(*)
	FROM ListingDetails_MarketPulse MP
	WHERE (
			MP.Idwebsite = @Idwebsite
			OR MP.Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND ZipCode = @Zipcode
		AND (
			ListingAgents LIKE '%' + @IdAgent + '%'
			OR @IdAgent IS NULL
			)
		AND CodeMarketStatus NOT IN (
			4
			,32
			)
		AND DataSourceType = 640
		AND MP.CodeListingType= 'S'

	SELECT @PocketListings = COUNT(*)
	FROM Listing_PocketListing
	WHERE Active = 1
		AND AddrZip = @Zipcode
		AND IdAgent = ISNULL(@PocketIdAgent, IdAgent)
		AND IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND Channel = 'Sales'

	IF @SquareFeetAvailableListings < 20
		AND @IdWebsite IN (
			170
			,600
			,607
			,617
			)
	BEGIN
		SET @AveragePricePerSquareFoot = 0
	END

	IF ISNULL(@BuyerNeeds, 0) > 0
		OR ISNULL(@ActiveListings, 0) > 0
		OR ISNULL(@PendingSales, 0) > 0
		OR ISNULL(@ClosedSales, 0) > 0
		OR ISNULL(@AverageTimeOnMarket, 0) > 0
		OR ISNULL(@AverageSoldPrice, 0) > 0
		SELECT @BuyerNeeds AS BuyerNeeds
			,@PocketListings AS PocketListings
			,0 AS ComingSoon
			,@ActiveListings AS ActiveListings
			,@PendingSales AS PendingSales
			,@ClosedSales AS ClosedSales
			,@AverageTimeOnMarket AS AverageTimeOnMarket
			,@AverageSoldPrice AS AverageSoldPrice
			,@AveragePricePerSquareFoot AS AveragePricePerSquareFoot
			,@BrokerListings AS BrokerListings
END
GO

GRANT EXEC
	ON [dbo].usp_GetMarketPulseByZipCode
	TO [crm]