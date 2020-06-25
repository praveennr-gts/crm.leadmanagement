SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersResultsByIdListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersResultsByIdListing
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersResultsByIdListing] 
	@IdListing VARCHAR(30),
	@IdAppUserContext INT
AS
BEGIN
	DECLARE 
		@Bedrooms INT,
		@Bathrooms INT,
		@MinPrice DECIMAL(18, 0),
		@MaxPrice DECIMAL(18, 0),
		@IdAccount INT,
		@IdAccountGroup INT,
		@IdAgent VARCHAR(30),
		@IdWebsite INT,
		@AccountHierarchy NVARCHAR(200),
		@RegionID NVARCHAR(30)

	SELECT 
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END,
		@AccountHierarchy = AccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser IN (
			SELECT IdAppUser
			FROM AppUser_Contexts WITH (NOLOCK)
			WHERE IdAppUserContext = @IdAppUserContext
			)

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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c 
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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c 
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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c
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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c 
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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c 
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
			LEFT JOIN [ext].[vw_SearchRegionsCountrycodes] c 
				ON LEFT(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

	SELECT a.IdContact
		,ISNULL(a.Firstname, '') AS FirstName
		,ISNULL(a.LastName, '') AS LastName
		,cee.Email
		,i.NAME AS LeadTypeName
		,a.IdContact AS Preference_IdContact
		,dbo.udf_CRM_GetContactBuyersRank(a.IdContact, NULL) AS Preference_Rank
	FROM Contact a WITH (NOLOCK)
		INNER JOIN ContactTypes ct
			ON a.IdContact = ct.IdContact
			AND ct.IdContactType = 5 --Residential Buyer
		LEFT JOIN ContactEmails cee WITH (NOLOCK) 
			ON a.IdContact = cee.IdContact
			AND cee.[Primary] = 1
		INNER JOIN ContactPreference e WITH (NOLOCK) 
			ON a.IdContact = e.IdContact
		INNER JOIN [Lead] g WITH (NOLOCK) 
			ON a.IdContact = g.IdContact
		INNER JOIN LeadType i WITH (NOLOCK) 
			ON g.IdLeadType = i.IdLeadType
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
	ORDER BY [Preference_Rank]
		
END


GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersResultsByIdListing
	TO [crm]
