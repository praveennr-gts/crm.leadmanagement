SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('AutoImportContactProfiles') IS NOT NULL
	DROP PROCEDURE AutoImportContactProfiles
GO

CREATE PROCEDURE [dbo].[AutoImportContactProfiles] @IdContact INT
	,@Location VARCHAR(500) = NULL
	,@Area VARCHAR(500) = NULL
	,@Address VARCHAR(30) = NULL
	,@City VARCHAR(100) = NULL
	,@State VARCHAR(100) = NULL
	,@Zip VARCHAR(20) = NULL
	,@Country VARCHAR(100) = NULL
	,@PropertyType INT = NULL
	,@IdListing VARCHAR(30)
	,@Budget DECIMAL(20, 2) = NULL
	,@LifeStyle VARCHAR(100) = NULL
	,@PriceMinRange DECIMAL(20, 2) = 0
	,@PriceMaxRange DECIMAL(20, 2) = NULL
	,@Bedrooms INT = NULL
	,@Bathrooms INT = NULL
	,@InteriorSizeMin INT = NULL
	,@InteriorSizeMax INT = NULL
	,@LotAcreage DECIMAL(8, 2) = NULL
	,@LevelOfInterest VARCHAR(500) = NULL
	,@ListingType VARCHAR(30) = NULL
	,@PrimaryResidence BIT = 0
	,@IncomeProperty BIT = 0
	,@DoormanRequired BIT = 0
	,@PetsAllowed BIT = 0
	,@HouseOwner BIT = 0
	,@Renter BIT = 0
	,@ListingAddress VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@ToProceed BIT
		,@IdProfileType INT
		,@IdLead INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM Contact a WITH (NOLOCK)
	WHERE Idcontact = @IdContact

	SELECT @IdLead = IdLead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	EXEC [usp_CRM_ContactListingAddressUpdate] @IdContact = @IdContact
		,@IdAccountGroup = @IdAccountGroup
		,@IdWebsite = @IdWebsite

	CREATE TABLE #TempListingsAmenities (
		Idlisting VARCHAR(30)
		,AmenitiesId INT
		)

	IF @IdAccountGroup = 10
		AND EXISTS (
			SELECT TOP 1 1
			FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdListing_Web = @IdListing
			)
	BEGIN
		SET @ToProceed = 1

		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@InteriorSizeMax = b.SqFeetInterior
			,@LotAcreage = b.LotAcreage
			,@ListingType = CASE 
				WHEN b.CodeListingType = 'S'
					THEN 'Sales'
				ELSE 'Rental'
				END
			,@Address = b.Address
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@PropertyType = b.CodePropertyType
			,@PriceMaxRange = b.Price
			,@Location = CASE 
				WHEN isnull(b.AddrNeighborhood, '') <> ''
					THEN Left(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ','
				ELSE ''
				END + CASE 
				WHEN isnull(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ','
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ',' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
			,@Area = CASE 
				WHEN ISNULL(b.AddrCountyPrimary, '') <> ''
					THEN Left(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) - 1)
				ELSE ''
				END
			,@ListingAddress = CASE 
				WHEN isnull(b.address, '') <> ''
					THEN b.address + ', '
				ELSE ''
				END + CASE 
				WHEN ISNULL(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ', ' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
		FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
				WHEN isnull(b.AddrCountry, '') <> ''
					THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

		INSERT INTO #TempListingsAmenities
		SELECT Idlisting_Web
			,value
		FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
		WHERE (
				Idlisting_Web = @IdListing
				OR Idlisting_Web IN (
					SELECT IdRecord
					FROM LeadRecordAssociation WITH (NOLOCK)
					WHERE IdLead = @IdLead
					)
				)
			AND VALUE IN (
				'87'
				,'318'
				,'879'
				,'270'
				,'382'
				,'895'
				,'839'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId = '87'
				)
			SET @IncomeProperty = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'318'
						,'879'
						)
				)
			SET @DoormanRequired = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'270'
						,'382'
						,'895'
						,'839'
						)
				)
			SET @PetsAllowed = 1
	END
	ELSE IF @IdAccountGroup = 170
		AND EXISTS (
			SELECT TOP 1 1
			FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdListing_Web = @IdListing
			)
	BEGIN
		SET @ToProceed = 1

		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@InteriorSizeMax = b.SqFeetInterior
			,@LotAcreage = b.LotAcreage
			,@ListingType = CASE 
				WHEN b.CodeListingType = 'S'
					THEN 'Sales'
				ELSE 'Rental'
				END
			,@Address = b.Address
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@PropertyType = b.CodePropertyType
			,@PriceMaxRange = b.Price
			,@Location = CASE 
				WHEN isnull(b.AddrNeighborhood, '') <> ''
					THEN Left(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ','
				ELSE ''
				END + CASE 
				WHEN isnull(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ','
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ',' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
			,@Area = CASE 
				WHEN ISNULL(b.AddrCountyPrimary, '') <> ''
					THEN Left(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) - 1)
				ELSE ''
				END
			,@ListingAddress = CASE 
				WHEN isnull(b.address, '') <> ''
					THEN b.address + ', '
				ELSE ''
				END + CASE 
				WHEN ISNULL(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ', ' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
		FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
				WHEN isnull(b.AddrCountry, '') <> ''
					THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

		INSERT INTO #TempListingsAmenities
		SELECT Idlisting_Web
			,value
		FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
		WHERE (
				Idlisting_Web = @IdListing
				OR Idlisting_Web IN (
					SELECT IdRecord
					FROM LeadRecordAssociation WITH (NOLOCK)
					WHERE IdLead = @IdLead
					)
				)
			AND VALUE IN (
				'87'
				,'318'
				,'879'
				,'270'
				,'382'
				,'895'
				,'839'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId = '87'
				)
			SET @IncomeProperty = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'318'
						,'879'
						)
				)
			SET @DoormanRequired = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'270'
						,'382'
						,'895'
						,'839'
						)
				)
			SET @PetsAllowed = 1
	END
	ELSE IF @IdAccountGroup = 526
		AND EXISTS (
			SELECT TOP 1 1
			FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdListing_Web = @IdListing
			)
	BEGIN
		SET @ToProceed = 1

		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@InteriorSizeMax = b.SqFeetInterior
			,@LotAcreage = b.LotAcreage
			,@ListingType = CASE 
				WHEN b.CodeListingType = 'S'
					THEN 'Sales'
				ELSE 'Rental'
				END
			,@Address = b.Address
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@PropertyType = b.CodePropertyType
			,@PriceMaxRange = b.Price
			,@Location = CASE 
				WHEN isnull(b.AddrNeighborhood, '') <> ''
					THEN Left(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ','
				ELSE ''
				END + CASE 
				WHEN isnull(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ','
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ',' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
			,@Area = CASE 
				WHEN ISNULL(b.AddrCountyPrimary, '') <> ''
					THEN Left(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) - 1)
				ELSE ''
				END
			,@ListingAddress = CASE 
				WHEN isnull(b.address, '') <> ''
					THEN b.address + ', '
				ELSE ''
				END + CASE 
				WHEN ISNULL(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ', ' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
		FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
				WHEN isnull(b.AddrCountry, '') <> ''
					THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

		INSERT INTO #TempListingsAmenities
		SELECT Idlisting_Web
			,value
		FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
		WHERE (
				Idlisting_Web = @IdListing
				OR Idlisting_Web IN (
					SELECT IdRecord
					FROM LeadRecordAssociation WITH (NOLOCK)
					WHERE IdLead = @IdLead
					)
				)
			AND VALUE IN (
				'87'
				,'318'
				,'879'
				,'270'
				,'382'
				,'895'
				,'839'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId = '87'
				)
			SET @IncomeProperty = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'318'
						,'879'
						)
				)
			SET @DoormanRequired = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'270'
						,'382'
						,'895'
						,'839'
						)
				)
			SET @PetsAllowed = 1
	END
	ELSE IF @IdAccountGroup = 279
		AND EXISTS (
			SELECT TOP 1 1
			FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdListing_Web = @IdListing
			)
	BEGIN
		SET @ToProceed = 1

		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@InteriorSizeMax = b.SqFeetInterior
			,@LotAcreage = b.LotAcreage
			,@ListingType = CASE 
				WHEN b.CodeListingType = 'S'
					THEN 'Sales'
				ELSE 'Rental'
				END
			,@Address = b.Address
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@PropertyType = b.CodePropertyType
			,@PriceMaxRange = b.Price
			,@Location = CASE 
				WHEN isnull(b.AddrNeighborhood, '') <> ''
					THEN Left(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ','
				ELSE ''
				END + CASE 
				WHEN isnull(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ','
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ',' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
			,@Area = CASE 
				WHEN ISNULL(b.AddrCountyPrimary, '') <> ''
					THEN Left(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) - 1)
				ELSE ''
				END
			,@ListingAddress = CASE 
				WHEN isnull(b.address, '') <> ''
					THEN b.address + ', '
				ELSE ''
				END + CASE 
				WHEN ISNULL(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ', ' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
				WHEN isnull(b.AddrCountry, '') <> ''
					THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

		INSERT INTO #TempListingsAmenities
		SELECT Idlisting_Web
			,value
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
		WHERE (
				Idlisting_Web = @IdListing
				OR Idlisting_Web IN (
					SELECT IdRecord
					FROM LeadRecordAssociation WITH (NOLOCK)
					WHERE IdLead = @IdLead
					)
				)
			AND VALUE IN (
				'87'
				,'318'
				,'879'
				,'270'
				,'382'
				,'895'
				,'839'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId = '87'
				)
			SET @IncomeProperty = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'318'
						,'879'
						)
				)
			SET @DoormanRequired = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'270'
						,'382'
						,'895'
						,'839'
						)
				)
			SET @PetsAllowed = 1
	END
	ELSE IF EXISTS (
			SELECT TOP 1 1
			FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdListing_Web = @IdListing
			)
	BEGIN
		SET @ToProceed = 1

		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@InteriorSizeMax = b.SqFeetInterior
			,@LotAcreage = b.LotAcreage
			,@ListingType = CASE 
				WHEN b.CodeListingType = 'S'
					THEN 'Sales'
				ELSE 'Rental'
				END
			,@Address = b.Address
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@PropertyType = b.CodePropertyType
			,@PriceMaxRange = b.Price
			,@Location = CASE 
				WHEN isnull(b.AddrNeighborhood, '') <> ''
					THEN Left(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ','
				ELSE ''
				END + CASE 
				WHEN isnull(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ','
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ',' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
			,@Area = CASE 
				WHEN ISNULL(b.AddrCountyPrimary, '') <> ''
					THEN Left(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) - 1)
				ELSE ''
				END
			,@ListingAddress = CASE 
				WHEN isnull(b.address, '') <> ''
					THEN b.address + ', '
				ELSE ''
				END + CASE 
				WHEN ISNULL(b.AddrCity, '') <> ''
					THEN Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
				ELSE ''
				END + isnull(AddrStateAbbr, '') + ', ' + CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN c.ISO3
				ELSE ''
				END
		FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
				WHEN isnull(b.AddrCountry, '') <> ''
					THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

		INSERT INTO #TempListingsAmenities
		SELECT Idlisting_Web
			,value
		FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND (
				Idlisting_Web = @IdListing
				OR Idlisting_Web IN (
					SELECT IdRecord
					FROM LeadRecordAssociation WITH (NOLOCK)
					WHERE Idlead = @IdLead
					)
				)
			AND VALUE IN (
				'87'
				,'318'
				,'879'
				,'270'
				,'382'
				,'895'
				,'839'
				)

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId = '87'
				)
			SET @IncomeProperty = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'318'
						,'879'
						)
				)
			SET @DoormanRequired = 1

		IF EXISTS (
				SELECT TOP 1 1
				FROM #TempListingsAmenities
				WHERE AmenitiesId IN (
						'270'
						,'382'
						,'895'
						,'839'
						)
				)
			SET @PetsAllowed = 1
	END

	IF @ListingType = 'Sales'
		SET @IdProfileType = 1

	IF @ListingType = 'Rental'
		SET @IdProfileType = 2

	IF EXISTS (
			SELECT TOP 1 1
			FROM ContactPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
			)
		AND @ListingType = 'sales'
		AND @ToProceed = 1
	BEGIN
		IF NOT EXISTS (
				SELECT 1
				FROM ContactPropertyType WITH (NOLOCK)
				WHERE Idcontact = @IdContact
					AND idpropertytype = @PropertyType
				)
			AND ISNULL(@PropertyType, '') <> ''
			INSERT INTO contactpropertytype (
				idcontact
				,idpropertytype
				)
			SELECT @IdContact
				,@PropertyType

		IF NOT EXISTS (
				SELECT 1
				FROM ContactLocation WITH (NOLOCK)
				WHERE Idcontact = @IdContact
					AND NAME = @Location
				)
			AND ISNULL(@Location, '') <> ''
			INSERT INTO ContactLocation (
				Idcontact
				,NAME
				)
			SELECT @IdContact
				,replace(@Location, ',,', ',')

		IF NOT EXISTS (
				SELECT 1
				FROM ContactArea WITH (NOLOCK)
				WHERE Idcontact = @IdContact
					AND NAME = @Area
				)
			AND ISNULL(@Area, '') <> ''
			INSERT INTO ContactArea (
				IdContact
				,NAME
				)
			SELECT @IdContact
				,@Area

		IF NOT EXISTS (
				SELECT 1
				FROM RecordLookup WITH (NOLOCK)
				WHERE IdRecord = @idlisting
				)
			INSERT INTO RecordLookup (
				IdRecord
				,channel
				)
			SELECT @idlisting
				,@ListingType

		IF @IdAccountGroup = 10
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND (
					a.Idlisting_Web IN (
						SELECT IdRecord
						FROM LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)
					OR a.Idlisting_Web = @IdListing
					)
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND (
					a.Idlisting_Web IN (
						SELECT IdRecord
						FROM LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)
					OR a.Idlisting_Web = @IdListing
					)
		END
		ELSE IF @IdAccountGroup = 526
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND (
					a.Idlisting_Web IN (
						SELECT IdRecord
						FROM LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)
					OR a.Idlisting_Web = @IdListing
					)
		END
		ELSE IF @IdAccountGroup = 279
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND (
					a.Idlisting_Web IN (
						SELECT IdRecord
						FROM LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)
					OR a.Idlisting_Web = @IdListing
					)
		END
		ELSE
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
			LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.IdWebsite = @IdWebsite
				AND (
					a.Idlisting_Web IN (
						SELECT IdRecord
						FROM LeadRecordAssociation WITH (NOLOCK)
						WHERE IdLead = @IdLead
						)
					OR a.Idlisting_Web = @IdListing
					)
		END

		UPDATE ContactPreference
		SET Bedrooms = CASE 
				WHEN @Bedrooms > 6
					THEN 6
				ELSE @Bedrooms
				END
			,Bathrooms = CASE 
				WHEN @Bathrooms > 6
					THEN 6
				ELSE @Bathrooms
				END
			,MaxPriceResidential = @PriceMaxRange
			,MinPriceResidential = @PriceMinRange
			,MinSqFtResidential = @InteriorSizeMin
			,MaxSqFtResidential = @InteriorSizeMax
			,LotAcreage = @LotAcreage
			,IsIncomeProperty = @IncomeProperty
			,IsDoormanRequired = @DoormanRequired
			,PetsAllowed = @PetsAllowed
			,ResidentialBudget = @budget
		WHERE idcontact = @IdContact
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM ContactPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
			)
		AND @ToProceed = 1
		AND @ListingType = 'sales'
	BEGIN
		INSERT INTO ContactPreference (
			idcontact
			,Bedrooms
			,Bathrooms
			,MaxPriceResidential
			,MaxSqFtResidential
			,LotAcreage
			,IsIncomeProperty
			,IsDoormanRequired
			,PetsAllowed
			,ResidentialBudget
			)
		SELECT @IdContact
			,CASE 
				WHEN @Bedrooms > 6
					THEN 6
				ELSE @Bedrooms
				END
			,CASE 
				WHEN @Bathrooms > 6
					THEN 6
				ELSE @Bathrooms
				END
			,@PriceMaxRange
			,@InteriorSizeMax
			,@LotAcreage
			,@IncomeProperty
			,@DoormanRequired
			,@PetsAllowed
			,@PriceMaxRange

		INSERT INTO contactpropertytype (
			idcontact
			,idpropertytype
			)
		SELECT @IdContact
			,@PropertyType

		INSERT INTO ContactLocation (
			idcontact
			,NAME
			)
		SELECT @idcontact
			,@Location

		INSERT INTO ContactArea (
			idcontact
			,NAME
			)
		SELECT @idcontact
			,@Area

		IF NOT EXISTS (
				SELECT 1
				FROM RecordLookup WITH (NOLOCK)
				WHERE IdRecord = @idlisting
				)
			INSERT INTO RecordLookup (
				IdRecord
				,channel
				)
			SELECT @idlisting
				,@ListingType

		INSERT INTO ContactChannel (
			IdContact
			,IdChannel
			)
		SELECT @IdContact
			,@IdProfileType
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM RenterPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
			)
		AND @ToProceed = 1
		AND @ListingType = 'Rental'
	BEGIN
		INSERT INTO RenterPreference (
			Idcontact
			,Idlisting
			,Address1
			,Address2
			,Country
			,STATE
			,City
			,Zip
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			,Budget
			)
		SELECT @IdContact
			,@IdListing
			,ISNULL(@Address, '')
			,''
			,@Country
			,@State
			,@City
			,ISNULL(@Zip, '')
			,@Bedrooms
			,@Bathrooms
			,0
			,@PriceMaxRange
			,@PriceMaxRange
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM RenterPreference
			WHERE IdContact = @IdContact
			)
		AND @ToProceed = 1
		AND @ListingType = 'Rental'
	BEGIN
		UPDATE RenterPreference
		SET Idlisting = @IdListing
			,Address1 = ISNULL(@Address, '')
			,Country = @Country
			,STATE = @State
			,City = @City
			,Zip = ISNULL(@Zip, '')
			,Bedrooms = @Bedrooms
			,Bathrooms = @Bathrooms
			,MinPrice = 0
			,MaxPrice = @PriceMaxRange
			,Budget = @PriceMaxRange
		WHERE Idcontact = @IdContact
	END
END
GO

GRANT EXEC
	ON [dbo].AutoImportContactProfiles
	TO [crm]