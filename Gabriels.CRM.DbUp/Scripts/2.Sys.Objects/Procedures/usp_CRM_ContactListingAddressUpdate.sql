SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_ContactListingAddressUpdate] @IdContact INT
	,@IdAccountGroup INT
	,@IdWebsite INT
	,@ListingType VARCHAR(30) = NULL
AS
BEGIN
	DECLARE @Idlead INT

	SELECT @Idlead = Idlead
	FROM LEAD WITH (NOLOCK)
	WHERE IdContact = @IdContact

	DECLARE @RegionId TABLE (
		RegionId DECIMAL(21, 0)
		,Location VARCHAR(500)
		,ListingType VARCHAR(30)
		)

	IF @IdAccountGroup = 10
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_SIR] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_SIR_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND d.IdLead = @Idlead
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_CIRE] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND (
				b.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR b.IdWebsite = CW.RegionIdWebsite
				)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE (
				a.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR a.IdWebsite = CW.RegionIdWebsite
				)
			AND d.IdLead = @Idlead
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_DE] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND (
				b.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR b.IdWebsite = CW.RegionIdWebsite
				)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE (
				a.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR a.IdWebsite = CW.RegionIdWebsite
				)
			AND d.IdLead = @Idlead
	END
	ELSE IF @IdAccountGroup = 680
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_CityHomes] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND (
				b.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR b.IdWebsite = CW.RegionIdWebsite
				)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_CityHomes_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
		WHERE (
				a.IdWebsite = CAST(@IdWebsite AS VARCHAR)
				OR a.IdWebsite = CW.RegionIdWebsite
				)
			AND d.IdLead = @Idlead
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_TTRSIR] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND d.IdLead = @Idlead
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_IBG3] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND d.IdLead = @Idlead
	END
	ELSE
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = b.NameCountryISO3
			,c.STATE = b.AddrStateAbbr
			,c.city = b.city
			,c.Zip = AddrZip
		FROM [ext].[vw_DP_Endeca_ListingsByIdWebsite_IB] b WITH (NOLOCK)
		INNER JOIN LeadRecordAssociation c WITH (NOLOCK) ON b.IdListing_web = c.IdRecord
		WHERE c.IdLead = convert(VARCHAR, @Idlead)
			AND b.Idwebsite = CAST(@IdWebsite AS VARCHAR)
			AND ISNULL(c.Address1, '') = ''

		INSERT INTO @RegionId (
			RegionId
			,Location
			,ListingType
			)
		SELECT DISTINCT CASE 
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
			,CASE 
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
			,CASE 
					WHEN b.CodeListingType = 'S'
						THEN 'Sales'
					ELSE 'Rental'
					END
		FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a
		INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] b ON a.IdListing = b.IdListing
		INNER JOIN LeadRecordAssociation d WITH (NOLOCK) ON a.IdListing_web = d.IdRecord
		LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c ON CASE 
				WHEN ISNULL(b.AddrCountry, '') <> ''
					THEN LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
				ELSE ''
				END = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND d.IdLead = @Idlead
	END

	IF ISNULL(@ListingType,'') <> 'Rental'
	INSERT INTO ContactLocation (
		Idcontact
		,NAME
		,IdRegion
		)
	SELECT @IdContact
		,REPLACE(Location, ',,', ',')
		,RegionId
	FROM @RegionId d
	LEFT JOIN ContactLocation l ON d.RegionId = l.IdRegion
		AND l.IdContact = @IdContact
	WHERE l.IdRegion IS NULL AND d.ListingType <> 'Rental'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_ContactListingAddressUpdate
	TO [crm]