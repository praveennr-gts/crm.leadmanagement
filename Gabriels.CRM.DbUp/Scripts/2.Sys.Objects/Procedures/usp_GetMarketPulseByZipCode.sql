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

	SELECT @IdAgent = Convert(VARCHAR, @IdWebsite) + '-a-' + IdAgent
		,@PocketIdAgent = IdAgent
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext
		AND RecordType = 2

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

	SELECT @PocketListings = COUNT(*)
	FROM Listing_PocketListing
	WHERE Active = 1
		AND ZipCode = @Zipcode
		AND IdAgent = ISNULL(@PocketIdAgent, IdAgent)
		AND IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)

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
		SELECT CASE 
				WHEN ISNULL(@BuyerNeeds, 0) > 0
					THEN CAST(@BuyerNeeds AS VARCHAR)
				ELSE 'N/A'
				END AS BuyerNeeds
			,CASE 
				WHEN ISNULL(@PocketListings, 0) > 0
					THEN CAST(@PocketListings AS VARCHAR)
				ELSE 'N/A'
				END AS PocketListings
			,'N/A' AS ComingSoon
			,CASE 
				WHEN ISNULL(@ActiveListings, 0) > 0
					THEN CAST(@ActiveListings AS VARCHAR)
				ELSE 'N/A'
				END AS ActiveListings
			,CASE 
				WHEN ISNULL(@PendingSales, 0) > 0
					THEN CAST(@PendingSales AS VARCHAR)
				ELSE 'N/A'
				END AS PendingSales
			,CASE 
				WHEN ISNULL(@ClosedSales, 0) > 0
					THEN CAST(@ClosedSales AS VARCHAR)
				ELSE 'N/A'
				END AS ClosedSales
			,CASE 
				WHEN ISNULL(@AverageTimeOnMarket, 0) > 0
					THEN CAST(@AverageTimeOnMarket AS VARCHAR)
				ELSE 'N/A'
				END AS AverageTimeOnMarket
			,CASE 
				WHEN ISNULL(@AverageSoldPrice, 0) > 0
					THEN CAST(@AverageSoldPrice AS VARCHAR)
				ELSE 'N/A'
				END AS AverageSoldPrice
			,CASE 
				WHEN ISNULL(@AveragePricePerSquareFoot, 0) > 0
					THEN CAST(@AveragePricePerSquareFoot AS VARCHAR)
				ELSE 'N/A'
				END AS AveragePricePerSquareFoot
			,CASE 
				WHEN ISNULL(@BrokerListings, 0) > 0
					THEN CAST(@BrokerListings AS VARCHAR)
				ELSE 'N/A'
				END AS BrokerListings
END
GO

GRANT EXEC
	ON [dbo].usp_GetMarketPulseByZipCode
	TO [crm]