SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetMarketPulseByZipCode') IS NOT NULL
	DROP PROCEDURE usp_GetMarketPulseByZipCode
GO

CREATE PROCEDURE [dbo].[usp_GetMarketPulseByZipCode] @IdWebsite INT
	,@Zipcode VARCHAR(24)
	,@IdAppUser INT = NULL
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

	SELECT @IdAgent = Convert(VARCHAR, @IdWebsite) + '-a-' + IdRecord
	FROM AppUser WITH(NOLOCK)
	WHERE IdAppUser = @IdAppUser
		AND RecordType = 2

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = a.IdAccount
	FROM Configuration_Feature a WITH (NOLOCK)
		INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
	WHERE b.IdWebsite = @IdWebsite

	CREATE TABLE #ListingDetails (
		Idlisting VARCHAR(50)
		,Zipcode VARCHAR(20)
		,CodeMarketStatus INT
		,DecodeMarketStatus VARCHAR(50)
		,Price DECIMAL(24, 2)
		,SoldDate DATETIME
		,LoadDate DATETIME
		,SquareFeet INT
		,ListingAgents VARCHAR(200)
		,DataSourceType INT
		)

	IF @IdAccountGroup = 10
	BEGIN
		INSERT INTO #ListingDetails (
			Idlisting
			,Zipcode
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,SoldDate
			,LoadDate
			,SquareFeet
			,ListingAgents
			,DataSourceType
			)
		SELECT a.IdListing_Web AS Idlisting
			,AddrZip
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](SoldOrRentedDate)
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](DateNewGTS)
			,CASE 
				WHEN ISNULL(SqFeetInterior, 0) > 0
					THEN Price / SqFeetInterior
				ELSE 0
				END
			,ISNULL(c.Value, '')
			,b.DataSourceType
		FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			INNER JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) 
				ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SIR_Endeca_ListingsAgents] c WITH (NOLOCK) 
				ON a.IdListing_Web = c.IdListing_Web
					AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND AddrZip = @Zipcode
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		INSERT INTO #ListingDetails (
			Idlisting
			,Zipcode
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,SoldDate
			,LoadDate
			,SquareFeet
			,ListingAgents
			,DataSourceType
			)
		SELECT a.IdListing_Web AS Idlisting
			,AddrZip
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](SoldOrRentedDate)
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](DateNewGTS)
			,CASE 
				WHEN ISNULL(SqFeetInterior, 0) > 0
					THEN Price / SqFeetInterior
				ELSE 0
				END
			,ISNULL(c.Value, '')
			,b.DataSourceType
		FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) 
				ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] c WITH (NOLOCK) 
				ON a.IdListing_Web = c.IdListing_Web
					AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND AddrZip = @Zipcode
	END
	ELSE IF @IdAccountGroup = 526
	Begin
	INSERT INTO #ListingDetails (
			Idlisting
			,Zipcode
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,SoldDate
			,LoadDate
			,SquareFeet
			,ListingAgents
			,DataSourceType
			)
		SELECT a.IdListing_Web AS Idlisting
			,AddrZip
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](SoldOrRentedDate)
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](DateNewGTS)
			,CASE 
				WHEN ISNULL(SqFeetInterior, 0) > 0
					THEN Price / SqFeetInterior
				ELSE 0
				END
			,ISNULL(c.Value, '')
			,b.DataSourceType
		FROM [ext].[vw_DE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			INNER JOIN [ext].[vw_DE_Endeca_Listings] b WITH (NOLOCK) 
				ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_DE_Endeca_ListingsAgents] c WITH (NOLOCK) 
				ON a.IdListing_Web = c.IdListing_Web
					AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND AddrZip = @Zipcode
	END
	ELSE IF @IdAccountGroup = 279
	Begin
	INSERT INTO #ListingDetails (
			Idlisting
			,Zipcode
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,SoldDate
			,LoadDate
			,SquareFeet
			,ListingAgents
			,DataSourceType
			)
		SELECT a.IdListing_Web AS Idlisting
			,AddrZip
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](SoldOrRentedDate)
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](DateNewGTS)
			,CASE 
				WHEN ISNULL(SqFeetInterior, 0) > 0
					THEN Price / SqFeetInterior
				ELSE 0
				END
			,ISNULL(c.Value, '')
			,b.DataSourceType
		FROM [ext].[vw_TTR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			INNER JOIN [ext].[vw_TTR_Endeca_Listings] b WITH (NOLOCK) 
				ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_TTR_Endeca_ListingsAgents] c WITH (NOLOCK) 
				ON a.IdListing_Web = c.IdListing_Web
					AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND AddrZip = @Zipcode
	END

	ELSE
	BEGIN
		INSERT INTO #ListingDetails (
			Idlisting
			,Zipcode
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,SoldDate
			,LoadDate
			,SquareFeet
			,ListingAgents
			,DataSourceType
			)
		SELECT a.IdListing_Web AS Idlisting
			,AddrZip
			,CodeMarketStatus
			,DecodeMarketStatus
			,Price
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](SoldOrRentedDate)
			,dbo.[udfEndeca_ConvertPOSIXToDateTime](DateNewGTS)
			,CASE 
				WHEN ISNULL(SqFeetInterior, 0) > 0
					THEN Price / SqFeetInterior
				ELSE 0
				END
			,ISNULL(c.Value, '')
			,b.DataSourceType
		FROM [ext].[vw_IB_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			INNER JOIN [ext].[vw_IB_Endeca_Listings] b WITH (NOLOCK) 
				ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_IB_Endeca_ListingsAgents] c WITH (NOLOCK) 
				ON a.IdListing_Web = c.IdListing_Web
					AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND AddrZip = @Zipcode
	END

	SELECT @BuyerNeeds = Count(a.Idcontact)
	FROM contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdLead = c.IdLead
	INNER JOIN #ListingDetails d ON c.IdRecord = d.Idlisting
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)

	SELECT @ActiveListings = Count(*)
	FROM #ListingDetails
	WHERE CodeMarketStatus NOT IN (
			4
			,32
			)

	SELECT @ClosedSales = Count(*)
	FROM Deal a WITH (NOLOCK)
	INNER JOIN #ListingDetails b WITH (NOLOCK) ON a.IdListing = b.Idlisting
	WHERE a.IdDealStatus = 20

	SELECT @PendingSales = Count(*)
	FROM #ListingDetails
	WHERE CodeMarketStatus = 16

	SELECT @AverageTimeOnMarket = avg(ISNULL(datediff(d, SoldDate, LoadDate), 0))
		,@AverageSoldPrice = Avg(ISNULL(Price, 0))
	FROM #ListingDetails
	WHERE CodeMarketStatus = 4

	SELECT @AveragePricePerSquareFoot = avg(SquareFeet)
	FROM #ListingDetails
	WHERE SquareFeet > 0

	SELECT @BrokerListings = Count(*)
	FROM #ListingDetails
	WHERE (
			ListingAgents LIKE '%' + @IdAgent + '%'
			OR @IdAgent IS NULL
			)
		AND CodeMarketStatus NOT IN (
			4
			,32
			)
		AND DataSourceType=640

	IF ISNULL(@BuyerNeeds, 0) > 0
		OR ISNULL(@ActiveListings, 0) > 0
		OR ISNULL(@PendingSales, 0) > 0
		OR ISNULL(@ClosedSales, 0) > 0
		OR ISNULL(@AverageTimeOnMarket, 0) > 0
		OR ISNULL(@AverageSoldPrice, 0) > 0
		SELECT @BuyerNeeds AS BuyerNeeds
			,0 AS PocketListings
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