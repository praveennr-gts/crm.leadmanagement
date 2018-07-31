SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsDetailsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsDetailsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetMLSListingsDetailsQuickSearchResults --- 3,'fort'
	@IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup = 10
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 170
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 526
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 279
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDetailsQuickSearchResults
	TO [crm]