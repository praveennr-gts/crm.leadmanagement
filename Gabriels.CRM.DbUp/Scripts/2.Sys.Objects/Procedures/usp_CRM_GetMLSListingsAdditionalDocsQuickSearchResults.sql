SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults] @IdAppUser INT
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
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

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
		LEFT JOIN [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults
	TO [crm]