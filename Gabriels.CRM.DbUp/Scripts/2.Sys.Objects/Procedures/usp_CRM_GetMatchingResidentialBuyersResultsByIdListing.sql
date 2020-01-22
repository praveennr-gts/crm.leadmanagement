SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMatchingResidentialBuyersResultsByIdListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMatchingResidentialBuyersResultsByIdListing
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMatchingResidentialBuyersResultsByIdListing] @IdListing VARCHAR(30)
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @Address1 NVARCHAR(150)
		,@Address2 NVARCHAR(150)
		,@Country NVARCHAR(30)
		,@State NVARCHAR(50)
		,@City NVARCHAR(50)
		,@Zip NVARCHAR(20)
		,@Bedrooms INT
		,@Bathrooms INT
		,@MinPrice DECIMAL(18, 0)
		,@MaxPrice DECIMAL(18, 0)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = AccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser IN (
			SELECT IdAppUser
			FROM AppUser_Contexts WITH (NOLOCK)
			WHERE IdAppUserContext = @IdAppUserContext
			)

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup = 10
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$SIREndecaServer$].[$SIREndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$SIREndecaServer$].[$SIREndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$SIREndecaServer$].[$SIREndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 170
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$CIREEndecaServer$].[$CIREEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$CIREEndecaServer$].[$CIREEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$CIREEndecaServer$].[$CIREEndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 526
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup = 279
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$TTREndecaServer$].[$TTREndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$TTREndecaServer$].[$TTREndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$TTREndecaServer$].[$TTREndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$IBG3EndecaServer$].[$IBG3EndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$IBG3EndecaServer$].[$IBG3EndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$IBG3EndecaServer$].[$IBG3EndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing
	ELSE
		SELECT @Bedrooms = b.BedRoom
			,@Bathrooms = b.BathsFull
			,@City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,@State = b.AddrStateAbbr
			,@Zip = b.AddrZip
			,@Country = c.ISO3
			,@MaxPrice = b.Price
		FROM [$IBEndecaServer$].[$IBEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [$IBEndecaServer$].[$IBEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [$IBEndecaServer$].[$IBEndecaDBName$].dbo.SearchRegionsCountrycodes c WITH (NOLOCK) ON Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1) = c.Country
		WHERE a.IdWebsite = @IdWebsite
			AND a.Idlisting_Web = @IdListing

	SELECT a.IdContact
		,ISNULL(a.Firstname, '') AS FirstName
		,ISNULL(a.LastName, '') AS LastName
		,cee.Email
		,i.NAME AS LeadTypeName
		,(
			CASE 
				WHEN CHARINDEX(ISNULL(@Address1, ''), ISNULL(f.Address1, '')) > 0
					THEN 1
				ELSE 0
				END
			) AS MatchType
		,a.IdContact AS Preference_IdContact
		,dbo.udf_CRM_GetContactBuyersRank(a.IdContact, NULL) AS Preference_Rank
	FROM contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails cee WITH (NOLOCK) ON a.IdContact = cee.IdContact
		AND cee.[Primary] = 1
	INNER JOIN ContactPreference e WITH (NOLOCK) ON a.idcontact = e.IdContact
	INNER JOIN [Lead] g WITH (NOLOCK) ON a.idcontact = g.IdContact
	INNER JOIN LeadType i WITH (NOLOCK) ON g.IdLeadType = i.IdLeadType
	LEFT JOIN LeadRecordAssociation f WITH (NOLOCK) ON g.IdLead = f.IdLead
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND ISNULL(e.Bedrooms, 0) <= @Bedrooms
		AND ISNULL(e.Bathrooms, 0) <= @Bathrooms
		AND (
			e.MinPriceResidential IS NULL
			OR e.MaxPriceResidential IS NULL
			OR (
				e.MinPriceResidential <= @MaxPrice
				AND e.MaxPriceResidential >= @MinPrice
				)
			)
		AND 1 = CASE 
			WHEN ISNULL(@Country, '') = ''
				THEN 1
			WHEN ISNULL(f.Country, '') = @Country
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@State, '') = ''
				THEN 1
			WHEN ISNULL(f.STATE, '') = @State
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@City, '') = ''
				THEN 1
			WHEN ISNULL(f.City, '') = @City
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@Zip, '') = ''
				THEN 1
			WHEN ISNULL(f.Zip, '') = @Zip
				THEN 1
			ELSE 0
			END
	ORDER BY [Preference_Rank]
		,MatchType DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMatchingResidentialBuyersResultsByIdListing
	TO [crm]