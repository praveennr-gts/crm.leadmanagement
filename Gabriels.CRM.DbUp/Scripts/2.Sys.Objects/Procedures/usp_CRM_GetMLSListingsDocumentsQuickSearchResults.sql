SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsDocumentsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsDocumentsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetMLSListingsDocumentsQuickSearchResults] @IdAppUser INT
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

	SELECT IdAppuser
	INTO #idappuser
	FROM AppUser WITH (NOLOCK)
	WHERE IdAccountGroup = 10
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
		LEFT JOIN [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$SIREndecaServer$].$SIREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$CIREEndecaServer$].$CIREEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$DEEndecaServer$].[$DEEndecaDBName$].dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$TTREndecaServer$].$TTREndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$IBG3EndecaServer$].$IBG3EndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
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
		LEFT JOIN [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON sr.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [$IBEndecaServer$].$IBEndecaDBName$.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE b.DataSourceType <> 640
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDocumentsQuickSearchResults
	TO [crm]