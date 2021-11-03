SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults] @IdAppUserContext INT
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
				THEN IdAgent
			ELSE NULL
			END
	FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT FileName
		,IdSource
	INTO #SearchResults
	FROM File_Protected WITH (NOLOCK)
	WHERE Active = 'Y'
		AND (
			IdAgent = @IdAgent
			OR @IdAgent IS NULL
			)
		AND FileName LIKE '%' + @SearchTerm + '%'
		AND IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)

	IF @IdAccountGroup = 10
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 170
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 526
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 680
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 279
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE IF @IdAccountGroup IN (
			524
			,584
			,605
			,536
			)
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	ELSE
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Additional Doc:' + sr.FileName AS Subtitle
			,sr.IdSource AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults
	TO [crm]