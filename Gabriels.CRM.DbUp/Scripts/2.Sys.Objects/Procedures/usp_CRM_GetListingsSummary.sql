SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetListingsSummary] @Email VARCHAR(100)
	,@IdWebsite INT
	,@IdContact INT = NULL
AS
BEGIN
	DECLARE @IdUser INT
		,@NumberofSalesInquiries INT
		,@NumberofSavedSalesListings INT
		,@MinPriceForSalesSavedListings MONEY
		,@MaxPriceForSalesSavedListings MONEY
		,@NumberofSavedSalesSearches INT
		,@NumberofRentalInquiries INT
		,@NumberofSavedRentalListings INT
		,@MinPriceForRentalSavedListings MONEY
		,@MaxPriceForRentalSavedListings MONEY
		,@NumberofSavedRentalSearches INT
		,@MostRecentlogin DATETIME
		,@IdLead INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@MinPriceSales DECIMAL
		,@MinPriceSalesPercent DECIMAL
		,@MaxPriceSales DECIMAL
		,@MaxPriceSalesPercent DECIMAL
		,@MinPriceRentals DECIMAL
		,@MinPriceRentalsPercent DECIMAL
		,@MaxPriceRentals DECIMAL
		,@MaxPriceRentalsPercent DECIMAL

	SELECT @IdLead = Idlead
	FROM Lead WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdUser = IdUser
		,@MostRecentlogin = LastLogin
	FROM Cache_MyPortfolio
	WHERE IdWebsite = @IdWebsite
		AND email = @Email

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM Contact WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @NumberofSalesInquiries = Count(*)
	FROM LeadRecordAssociation a
	INNER JOIN RecordLookup b ON a.IdRecord = b.IdRecord
	WHERE a.IdLead = @IdLead
		AND b.Channel = 'sales'

	CREATE TABLE #tempcount (
		EntryType VARCHAR(30)
		,Channel VARCHAR(30)
		,MinPrice DECIMAL(24, 0)
		,MaxPrice DECIMAL(24, 0)
		,counts INT
		)

	IF @IdAccountGroup = 10
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,--((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_SIR_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,---((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,---((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_DE_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_DE_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE IF @IdAccountGroup = 618
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,---((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_NYPortal_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,--((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_TTR_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_TTR_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,---((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_IBG3_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_IBG3_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END
	ELSE
	BEGIN
		INSERT INTO #tempcount (
			EntryType
			,Channel
			,MinPrice
			,MaxPrice
			,counts
			)
		SELECT EntryType
			,Channel
			,Min(c.Price)
			,Max(c.Price)
			,---((sum(ISNULL(c.price,0.00))*20)/100) as 'twenty',
			count(*) AS counts
		FROM vw_Personalization_Saved_Searches_Listings a
		LEFT JOIN [ext].[vw_IB_Endeca_ListingsByIdWebsite] b WITH (NOLOCK) ON a.CallString = b.IdListing_Web
			AND b.IdwebSite = @IdWebsite
		LEFT JOIN [ext].[vw_IB_Endeca_Listings] c WITH (NOLOCK) ON b.IdListing = c.IdListing
		WHERE iduser = @IdUser
		GROUP BY EntryType
			,channel
	END

	SELECT @MinPriceSales = MinPrice
		,@MaxPriceSales = MaxPrice
	FROM #tempcount
	WHERE EntryType = 'Listing'
		AND Channel = 'sales'

	SELECT @MinPriceRentals = MinPrice
		,@MaxPriceRentals = MaxPrice
	FROM #tempcount
	WHERE EntryType = 'Listing'
		AND Channel = 'rentals'

	SET @MinPriceForSalesSavedListings = @MinPriceSales - ((ISNULL(@MinPriceSales, 0.00) * 20) / 100)
	SET @MaxPriceForSalesSavedListings = @MaxPriceSales + ((ISNULL(@MaxPriceSales, 0.00) * 20) / 100)
	SET @MinPriceForRentalSavedListings = @MinPriceRentals - ((ISNULL(@MinPriceRentals, 0.00) * 20) / 100)
	SET @MaxPriceForRentalSavedListings = @MaxPriceRentals + ((ISNULL(@MaxPriceRentals, 0.00) * 20) / 100)

	SELECT @NumberofSavedSalesListings = counts
	FROM #tempcount
	WHERE EntryType = 'Listing'
		AND Channel = 'sales'

	SELECT @NumberofSavedSalesSearches = counts
	FROM #tempcount
	WHERE EntryType = 'search'
		AND Channel = 'sales'

	SELECT @NumberofRentalInquiries = Count(*)
	FROM LeadRecordAssociation a
	INNER JOIN RecordLookup b ON a.IdRecord = b.IdRecord
	WHERE a.IdLead = @IdLead
		AND b.Channel = 'rentals'

	SELECT @NumberofSavedRentalListings = counts
	FROM #tempcount
	WHERE EntryType = 'Listing'
		AND Channel = 'rentals'

	SELECT @NumberofSavedRentalSearches = counts
	FROM #tempcount
	WHERE EntryType = 'search'
		AND Channel = 'rentals'

	SELECT @NumberofSalesInquiries AS 'NumberOfSalesInquiries'
		,@NumberofSavedSalesListings AS 'NumberOfSavedSalesListings'
		,@MinPriceForSalesSavedListings AS 'MinPriceForSalesSavedListings'
		,@MaxPriceForSalesSavedListings AS 'MaxPriceForSalesSavedListings'
		,@NumberofSavedSalesSearches AS 'NumberOfSavedSalesSearches'
		,@NumberofRentalInquiries AS 'NumberOfRentalInquiries'
		,@NumberofSavedRentalListings AS 'NumberOfSavedRentalListings'
		,@MinPriceForRentalSavedListings AS 'MinPriceForRentalSavedListings'
		,@MaxPriceForRentalSavedListings AS 'MaxPriceForRentalSavedListings'
		,@NumberofSavedRentalSearches AS 'NumberOfSavedRentalSearches'
		,@MostRecentlogin AS 'MostRecentlogin'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsSummary
	TO [crm]
GO

