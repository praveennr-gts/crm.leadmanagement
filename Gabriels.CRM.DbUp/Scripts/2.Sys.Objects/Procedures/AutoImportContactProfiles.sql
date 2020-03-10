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
		,@IdRecord VARCHAR(30)
		,@SQL_Exists NVARCHAR(MAX)
		,@PARAMDEFINITION_Exists NVARCHAR(MAX)
		,@Id INT
		,@SQL_Assign NVARCHAR(MAX)
		,@PARAMDEFINITION_Assign NVARCHAR(MAX)
		,@SQL_Insert NVARCHAR(MAX)
		,@SQL_Update NVARCHAR(MAX)
		,@PARAMDEFINITION_Update NVARCHAR(MAX)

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

	SELECT @IdRecord = IdRecord
	FROM LeadRecordAssociation WITH (NOLOCK)
	WHERE IdLead = @IdLead

	EXEC [usp_CRM_ContactListingAddressUpdate] @IdContact = @IdContact
		,@IdAccountGroup = @IdAccountGroup
		,@IdWebsite = @IdWebsite

	CREATE TABLE #TempListingsAmenities (
		Idlisting VARCHAR(30)
		,AmenitiesId INT
		)

	IF @IdAccountGroup = 10
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$SIREndecaServer$],''select top 1 1 as id from $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$SIREndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN $SIREndecaDBName$.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$SIREndecaServer$],''SELECT Idlisting_Web,value from $SIREndecaDBName$.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$CIREEndecaServer$],''select top 1 1 as id from $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$CIREEndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN $CIREEndecaDBName$.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$CIREEndecaServer$],''SELECT Idlisting_Web,value from $CIREEndecaDBName$.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$DEEndecaServer$],''select top 1 1 as id from [$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$DEEndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM [$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN [$DEEndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$DEEndecaServer$],''SELECT Idlisting_Web,value from [$DEEndecaDBName$].dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$TTREndecaServer$],''select top 1 1 as id from $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$TTREndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN $TTREndecaDBName$.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$TTREndecaServer$],''SELECT Idlisting_Web,value from $TTREndecaDBName$.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$IBG3EndecaServer$],''select top 1 1 as id from $IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$IBG3EndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM $IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN $IBG3EndecaDBName$.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$IBG3EndecaServer$],''SELECT Idlisting_Web,value from $IBG3EndecaDBName$.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END
	ELSE
	BEGIN
		SET @SQL_Exists = 'Select @Id = id from Openquery([$IBEndecaServer$],''select top 1 1 as id from $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite WITH (NOLOCK)
		WHERE IdWebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and IdListing_web=''''' + @IdListing + ''''''')'
		SET @PARAMDEFINITION_Exists = N'@Id int OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Exists
			,@PARAMDEFINITION_Exists
			,@Id = @Id OUTPUT

		IF @Id = 1
		BEGIN
			SET @ToProceed = 1
			SET @SQL_Assign = 
				'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@InteriorSizeMax=InteriorSizeMax,@LotAcreage=LotAcreage,@ListingType=ListingType,
@Address=Address,@City=City,@State=State,@Zip=Zip,@Country=Country,@PropertyType=PropertyType,
@PriceMaxRange=PriceMaxRange,@Location=Location,@Area=Area,@ListingAddress=ListingAddress
from Openquery([$IBEndecaServer$],''SELECT b.BedRoom as Bedrooms,b.BathsFull as Bathrooms,b.SqFeetInterior as InteriorSizeMax ,b.LotAcreage as LotAcreage,
CASE WHEN b.CodeListingType = ''''S'''' THEN ''''Sales'''' ELSE ''''Rental'''' END as ListingType,b.Address as Address,Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) as City,
b.AddrStateAbbr as State,b.AddrZip as Zip,c.ISO3 as Country,b.CodePropertyType as PropertyType,b.Price as PriceMaxRange,
CASE WHEN isnull(b.AddrNeighborhood, '''''''') <> '''''''' THEN Left(b.AddrNeighborhood, CHARINDEX('''':'''', b.AddrNeighborhood) - 1) + '''','''' ELSE '''''''' END + 
CASE WHEN isnull(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''','''' ELSE '''''''' END + 
isnull(AddrStateAbbr, '''''''') + '''','''' + 
CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as Location,
CASE WHEN ISNULL(b.AddrCountyPrimary, '''''''') <> '''''''' THEN Left(b.AddrCountyPrimary, CHARINDEX('''':'''', b.AddrCountyPrimary) - 1) ELSE '''''''' END as Area,
CASE WHEN isnull(b.address, '''''''') <> '''''''' THEN b.address + '''', '''' ELSE '''''''' END + CASE 
WHEN ISNULL(b.AddrCity, '''''''') <> '''''''' THEN Left(b.AddrCity, CHARINDEX('''':'''', b.AddrCity) - 1) + '''', ''''
ELSE '''''''' END + isnull(AddrStateAbbr, '''''''') + '''', '''' + CASE WHEN ISNULL(b.AddrCountry, '''''''') <> '''''''' THEN c.ISO3 ELSE '''''''' END as ListingAddress
FROM $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing LEFT JOIN $IBEndecaDBName$.dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON CASE 
WHEN isnull(b.AddrCountry, '''''''') <> '''''''' THEN Left(b.AddrCountry, CHARINDEX('''':'''', b.AddrCountry) - 1) ELSE '''''''' END = c.Country 
Where a.Idwebsite =' 
				+ CAST(@IdWebsite AS VARCHAR) + '  and a.IdListing_web=''''' + @IdListing + ''''''')'
			SET @SQL_Insert = 'INSERT INTO #TempListingsAmenities '
			SET @SQL_Insert = @SQL_Insert + 'Select Idlisting_Web,value from Openquery([$IBEndecaServer$],''SELECT Idlisting_Web,value from $IBEndecaDBName$.dbo.Endeca_ListingsAmenities_ByIdWebsite WITH (NOLOCK)
	WHERE (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''') AND VALUE IN (''''87'''',''''318'''',''''879'''',''''270'''',''''382'''',''''895'''',''''839'''')'')'

			EXECUTE SP_EXECUTESQL @SQL_Insert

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
	END

	SET @PARAMDEFINITION_Assign = N'@Bedrooms INT OUTPUT,@Bathrooms INT OUTPUT,@InteriorSizeMax INT OUTPUT,@LotAcreage DECIMAL(8, 2) OUTPUT,@ListingType VARCHAR(30) OUTPUT,@Address VARCHAR(30) OUTPUT,@City VARCHAR(100) OUTPUT,@State VARCHAR(100) OUTPUT,@Zip VARCHAR(20) OUTPUT,
	@Country VARCHAR(100) OUTPUT,@PropertyType INT OUTPUT,@PriceMaxRange DECIMAL(20, 2) OUTPUT,@Location VARCHAR(500) OUTPUT,@Area VARCHAR(500) OUTPUT,@ListingAddress VARCHAR(500) OUTPUT';

	EXECUTE SP_EXECUTESQL @SQL_Assign
		,@PARAMDEFINITION_Assign
		,@Bedrooms = @Bedrooms OUTPUT
		,@Bathrooms = @Bathrooms OUTPUT
		,@InteriorSizeMax = @InteriorSizeMax OUTPUT
		,@LotAcreage = @LotAcreage OUTPUT
		,@ListingType = @ListingType OUTPUT
		,@Address = @Address OUTPUT
		,@City = @City OUTPUT
		,@State = @State OUTPUT
		,@Zip = @Zip OUTPUT
		,@Country = @Country OUTPUT
		,@PropertyType = @PropertyType OUTPUT
		,@PriceMaxRange = @PriceMaxRange OUTPUT
		,@Location = @Location OUTPUT
		,@Area = @Area OUTPUT
		,@ListingAddress = @ListingAddress OUTPUT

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
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$SIREndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM $SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$CIREEndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM $CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END
		ELSE IF @IdAccountGroup = 526
		BEGIN
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$DEEndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM [$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END
		ELSE IF @IdAccountGroup = 279
		BEGIN
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$TTREndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM $TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,536
				)
		BEGIN
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$IBG3EndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM $IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END
		ELSE
		BEGIN
			SET @SQL_Update = 'Select @Bedrooms = Bedrooms,@Bathrooms=Bathrooms,@budget=budget,@PriceMinRange=PriceMinRange,@PriceMaxRange=PriceMaxRange,
@InteriorSizeMin=InteriorSizeMin,@InteriorSizeMax=InteriorSizeMax
from Openquery([$IBEndecaServer$],''SELECT MIN(ISNULL(b.BedRoom, 0)) as Bedrooms,MIN(ISNULL(b.BathsFull, 0)) as Bathrooms,AVG(ISNULL(b.Price, 0)) as budget, 
MIN(ISNULL(b.Price, 0)) as PriceMinRange,MAX(ISNULL(b.Price, 0)) as PriceMaxRange,MIN(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMin,MAX(ISNULL(b.SqFeetInterior, 0)) as InteriorSizeMax 
FROM $IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) LEFT JOIN 
		$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing  
Where a.Idwebsite =' + CAST(@IdWebsite AS VARCHAR) + '  and (IdListing_web=''''' + @IdListing + '''''  OR IdListing_web=''''' + @IdRecord + ''''')'')'
		END

		SET @PARAMDEFINITION_Update = N'@Bedrooms INT OUTPUT,@Bathrooms INT OUTPUT,@Budget DECIMAL(20, 2) OUTPUT,@PriceMinRange DECIMAL(20, 2) OUTPUT,@PriceMaxRange DECIMAL(20, 2) OUTPUT,@InteriorSizeMin INT OUTPUT,@InteriorSizeMax INT OUTPUT';

		EXECUTE SP_EXECUTESQL @SQL_Update
			,@PARAMDEFINITION_Update
			,@Bedrooms = @Bedrooms OUTPUT
			,@Bathrooms = @Bathrooms OUTPUT
			,@budget = @budget OUTPUT
			,@PriceMinRange = @PriceMinRange OUTPUT
			,@PriceMaxRange = @PriceMaxRange OUTPUT
			,@InteriorSizeMin = @InteriorSizeMin OUTPUT
			,@InteriorSizeMax = @InteriorSizeMax OUTPUT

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