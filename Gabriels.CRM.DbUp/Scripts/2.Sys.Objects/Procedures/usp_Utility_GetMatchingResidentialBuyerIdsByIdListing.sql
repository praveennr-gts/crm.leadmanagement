SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetMatchingResidentialBuyerIdsByIdListing]
	@IdListing VARCHAR(110),
	@IdAgent VARCHAR(50)
AS
BEGIN
	DECLARE 
		@Bedrooms INT,
		@Bathrooms INT,
		@MinPrice DECIMAL(18, 0),
		@MaxPrice DECIMAL(18, 0),
		@IdAccount INT,
		@IdAccountGroup INT,
		@IdWebsite INT,
		@AccountHierarchy NVARCHAR(200),
		@RegionID NVARCHAR(30)

	SELECT
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
		@IdAccountGroup = IdAccountGroup,
		@AccountHierarchy = AccountHierarchy
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAgent = @IdAgent

	SELECT 
		@IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup = 10
		SELECT 
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 170
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 526
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 680
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_CityHomes_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 279
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE
		SELECT
			@Bedrooms	= b.BedRoom,
			@Bathrooms	= b.BathsFull,
			@MaxPrice	= b.Price,
			@RegionId	=	CASE 
								WHEN CHARINDEX('^', b.AddrNeighborhood) > 0 
									THEN SUBSTRING(
												LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1), 
												CHARINDEX(':', LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1)) + 1, 
												LEN(LEFT(b.AddrNeighborhood, CHARINDEX('^', b.AddrNeighborhood) - 1))
											)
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
		FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b 
			ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SearchRegionsCountryCodes] c
			ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

	SELECT 
		a.IdContact		
	FROM Contact a WITH (NOLOCK)
		INNER JOIN ContactTypes ct
			ON a.IdContact = ct.IdContact
			AND ct.IdContactType = 5 --Residential Buyer
		INNER JOIN ContactPreference e WITH (NOLOCK) 
			ON a.idcontact = e.IdContact	
		INNER JOIN ContactLocation cl WITH (NOLOCK) 
			ON a.IdContact = cl.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND ISNULL(NULLIF(e.Bedrooms, -1), 0) <= ISNULL(@Bedrooms, 0)
		AND ISNULL(NULLIF(e.Bathrooms, -1), 0) <= ISNULL(@Bathrooms, 0)
		AND (
			e.MinPriceResidential IS NULL
			OR e.MaxPriceResidential IS NULL
			OR (
				e.MinPriceResidential <= ISNULL(@MaxPrice, 0)
				AND e.MaxPriceResidential >= ISNULL(@MinPrice, 0)
				)
			)
		AND 
			(
				@RegionID LIKE CAST(cl.IdRegion AS NVARCHAR(30)) + '%'
				OR
				CAST(cl.IdRegion AS NVARCHAR(30)) LIKE @RegionID + '%'
			)
	

END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetMatchingResidentialBuyerIdsByIdListing
	TO [crm]