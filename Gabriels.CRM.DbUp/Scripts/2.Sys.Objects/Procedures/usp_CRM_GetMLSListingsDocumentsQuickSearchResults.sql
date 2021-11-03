SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetMLSListingsDocumentsQuickSearchResults] 
	@IdAppUserContext INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT
		,@IdAppUser INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdAppuser
	INTO #idappuser
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)

	SELECT pd.DocumentName
		,lp.IdListing
	INTO #SearchResults
	FROM PrintDocuments pd WITH (NOLOCK)
	INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
	INNER JOIN #idappuser id WITH (NOLOCK) ON pd.IdAppuser = id.idappuser
	WHERE pd.Active = 'Y'
		AND (
			pd.IdAppuser = @IdAppUser
			OR @IdAgent IS NULL
			)
		AND pd.DocumentName LIKE '%' + @SearchTerm + '%'

	IF @IdAccountGroup = 10
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 680
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_CityHomes_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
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
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
	ELSE
	BEGIN
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(b.Address, '') = ''
						THEN ''
					ELSE b.Address + ', '
					END
				) + SUBSTRING(b.AddrCity, 0, CHARINDEX(':', b.AddrCity)) + ', ' + b.AddrStateAbbr + ', ' + b.AddrZip AS Title
			,'Document: ' + sr.DocumentName AS Subtitle
			,sr.IdListing AS Id
		FROM #SearchResults sr WITH (NOLOCK)
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDocumentsQuickSearchResults
	TO [crm]