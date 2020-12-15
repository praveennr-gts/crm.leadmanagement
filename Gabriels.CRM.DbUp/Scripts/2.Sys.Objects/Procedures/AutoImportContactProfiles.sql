SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[AutoImportContactProfiles] @IdContact INT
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
		,@ToProceed BIT = 0
		,@IdProfileType INT
		,@IdLead INT
		,@IdRecord VARCHAR(30)
		,@Id INT
		,@RegionId DECIMAL(21, 0)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM Contact a WITH (NOLOCK)
	WHERE Idcontact = @IdContact

	SELECT @IdLead = IdLead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	SELECT @IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdRecord = IdRecord
	FROM LeadRecordAssociation WITH (NOLOCK)
	WHERE IdLead = @IdLead

	EXEC [usp_CRM_ContactListingAddressUpdate] @IdContact = @IdContact
		,@IdAccountGroup = @IdAccountGroup
		,@IdWebsite = @IdWebsite

	DECLARE @TempListingsAmenities AS TABLE (
		Idlisting VARCHAR(30)
		,AmenitiesId INT
		)

	IF @IdAccountGroup = 10
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_SIR_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.Idwebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_SIR_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.Idwebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_CIRE_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.Idwebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_IndBrokersG2_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE IF @IdAccountGroup = 618
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_NYPortal_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.Idwebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_NYPortal_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.Idwebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_SIRAffG1_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.IdWebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_IndBrokersG3_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END
	ELSE
	BEGIN
		SET @Id = (
				SELECT TOP 1 1
				FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] WITH (NOLOCK)
				WHERE IdWebsite = @IdWebsite
					AND IdListing_web = @IdListing
				)

		IF @Id = 1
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
				,@RegionId = CASE 
					WHEN CHARINDEX('^', b.AddrNeighborhood) > 0
						THEN SUBSTRING(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)))
					WHEN CHARINDEX(':', b.AddrNeighborhood) > 0
						THEN SUBSTRING(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) + 1, LEN(b.AddrNeighborhood))
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN SUBSTRING(b.AddrCity, CHARINDEX(':', b.AddrCity) + 1, LEN(b.AddrCity))
					WHEN CHARINDEX(':', b.AddrCountyPrimary) > 0
						THEN SUBSTRING(b.AddrCountyPrimary, CHARINDEX(':', b.AddrCountyPrimary) + 1, LEN(b.AddrCountyPrimary))
					WHEN CHARINDEX(':', b.AddrState) > 0
						THEN SUBSTRING(b.AddrState, CHARINDEX(':', b.AddrState) + 1, LEN(b.AddrState))
					WHEN CHARINDEX(':', b.AddrCountry) > 0
						THEN SUBSTRING(b.AddrCountry, CHARINDEX(':', b.AddrCountry) + 1, LEN(b.AddrCountry))
					END
				,@Address = b.Address
				,@City = CASE 
					WHEN CHARINDEX(':', b.AddrCity) > 0
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
					ELSE b.AddrCity
					END
				,@State = b.AddrStateAbbr
				,@Zip = b.AddrZip
				,@Country = c.ISO3
				,@PropertyType = b.CodePropertyType
				,@PriceMaxRange = b.Price
				,@Location = CASE 
					WHEN ISNULL(b.AddrNeighborhood, '') <> ''
						THEN LEFT(b.AddrNeighborhood, CHARINDEX(':', b.AddrNeighborhood) - 1) + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrCity, '') <> ''
						THEN LEFT(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1) + ', '
					ELSE ''
					END + ISNULL(AddrStateAbbr, '') + ', ' + CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN c.ISO3
					ELSE ''
					END
			FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a
			INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] b ON a.IdListing = b.IdListing
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
					WHEN ISNULL(b.AddrCountry, '') <> ''
						THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
					ELSE ''
					END = c.Country
			WHERE a.IdWebsite = @IdWebsite
				AND a.IdListing_Web = @IdListing

			INSERT INTO @TempListingsAmenities
			SELECT Idlisting_Web
				,Value
			FROM [ext].[vw_IndBrokers_Endeca_ListingsAmenities_ByIdWebsite] WITH (NOLOCK)
			WHERE (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
					FROM @TempListingsAmenities
					WHERE AmenitiesId = '87'
					)
				SET @IncomeProperty = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'318'
							,'879'
							)
					)
				SET @DoormanRequired = 1

			IF EXISTS (
					SELECT TOP 1 1
					FROM @TempListingsAmenities
					WHERE AmenitiesId IN (
							'270'
							,'382'
							,'895'
							,'839'
							)
					)
				SET @PetsAllowed = 1
		END
	END

	IF @ListingType = 'Sales'
		SET @IdProfileType = 1

	IF @ListingType = 'Rental'
		SET @IdProfileType = 2

	IF EXISTS (
			SELECT TOP 1 1
			FROM BuyerPreference WITH (NOLOCK)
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
				WHERE IdContact = @IdContact
					AND IdRegion = @RegionId
				)
			AND ISNULL(@RegionId, 0) > 0
			INSERT INTO ContactLocation (
				Idcontact
				,NAME
				,IdRegion
				)
			SELECT @IdContact
				,REPLACE(@Location, ',,', ',')
				,@RegionId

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
			FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
			FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
			FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
					)
		END
		ELSE IF @IdAccountGroup = 618
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [ext].[vw_NYPortal_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_NYPortal_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
			FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
					)
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
		BEGIN
			SELECT @Bedrooms = MIN(ISNULL(b.BedRoom, 0))
				,@Bathrooms = MIN(ISNULL(b.BathsFull, 0))
				,@budget = AVG(ISNULL(b.Price, 0))
				,@PriceMinRange = MIN(ISNULL(b.Price, 0))
				,@PriceMaxRange = MAX(ISNULL(b.Price, 0))
				,@InteriorSizeMin = MIN(ISNULL(b.SqFeetInterior, 0))
				,@InteriorSizeMax = MAX(ISNULL(b.SqFeetInterior, 0))
			FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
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
			FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			WHERE a.Idwebsite = @IdWebsite
				AND (
					IdListing_web = @IdListing
					OR IdListing_web = @IdRecord
					)
		END

		UPDATE BuyerPreference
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
			FROM BuyerPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
			)
		AND @ToProceed = 1
		AND @ListingType = 'sales'
	BEGIN
		INSERT INTO BuyerPreference (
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

		INSERT INTO ContactPropertyType (
			IdContact
			,IdPropertyType
			)
		SELECT @IdContact
			,@PropertyType

		IF @RegionId > 0
		BEGIN
			INSERT INTO ContactLocation (
				idcontact
				,NAME
				,IdRegion
				)
			SELECT @idcontact
				,REPLACE(@Location, ',,', ',')
				,@RegionId
		END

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
			)
		SELECT @IdContact
			,@IdListing
			,ISNULL(@Address, '')
			,''
			,@Country
			,@State
			,@City
			,ISNULL(@Zip, '')
			,ISNULL(@Bedrooms, 0)
			,ISNULL(@Bathrooms, 0)
			,0
			,@PriceMaxRange
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM RenterPreference
			WHERE IdContact = @IdContact
				AND IdListing = @IdListing
			)
		AND @ToProceed = 1
		AND @ListingType = 'Rental'
	BEGIN
		UPDATE RenterPreference
		SET Address1 = ISNULL(@Address, '')
			,Country = @Country
			,STATE = @State
			,City = @City
			,Zip = ISNULL(@Zip, '')
			,Bedrooms = @Bedrooms
			,Bathrooms = @Bathrooms
			,MinPrice = 0
			,MaxPrice = @PriceMaxRange
		WHERE Idcontact = @IdContact

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM RenterBudget
				WHERE IdContact = @IdContact
				)
			INSERT INTO RenterBudget (
				IdContact
				,RenterBudget
				)
			SELECT @IdContact
				,@PriceMaxRange
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM BuyerPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
			)
		AND @ToProceed = 0
		AND @ListingType = 'sales'
	BEGIN
		INSERT INTO BuyerPreference (
			Idcontact
			,Bedrooms
			,Bathrooms
			,MaxPriceResidential
			,MaxSqFtResidential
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
			,@PriceMaxRange
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM RenterPreference WITH (NOLOCK)
			WHERE IdContact = @IdContact
				AND IdListing = @IdListing
			)
		AND @ToProceed = 0
		AND @ListingType = 'Rental'
	BEGIN
		INSERT INTO RenterPreference (
			Idcontact
			,Idlisting
			,Bedrooms
			,Bathrooms
			,MinPrice
			,MaxPrice
			)
		SELECT @IdContact
			,@IdListing
			,ISNULL(@Bedrooms, 0)
			,ISNULL(@Bathrooms, 0)
			,0
			,@PriceMaxRange

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM RenterBudget
				WHERE IdContact = @IdContact
				)
			INSERT INTO RenterBudget (
				IdContact
				,RenterBudget
				)
			SELECT @IdContact
				,@PriceMaxRange
	END
END
GO

GRANT EXEC
	ON [dbo].AutoImportContactProfiles
	TO [crm]