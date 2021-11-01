SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetMLSListingsDetailsQuickSearchResults] --- 3,'fort'
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@SQL NVARCHAR(MAX)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @IdAccountGroup = 10
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 680
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
	ELSE
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'' AS Subtitle
			,a.IdListing_Web AS Id
		FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
			AND a.IdWebsite = @IdWebsite
		WHERE b.addrdisplay LIKE '%' + @SearchTerm + '%'
			OR b.IdMLS LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDetailsQuickSearchResults
	TO [crm]