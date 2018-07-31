SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsDocumentsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsDocumentsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetMLSListingsDocumentsQuickSearchResults @IdAppUser INT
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

	SELECT IdAppuser
	INTO #idappuser
	FROM AppUser WITH (NOLOCK)
	WHERE IdAccountGroup = 10
		AND IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)

	IF @IdAccountGroup = 10
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Document: ' + pd.DocumentName AS Subtitle
			,lp.IdListing AS Id
		FROM PrintDocuments pd WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
		INNER JOIN #idappuser id ON pd.IdAppuser = id.idappuser
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON lp.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE pd.Active = 'Y'
			AND (
				pd.IdAppuser = @IdAppUser
				OR @IdAgent IS NULL
				)
			AND pd.DocumentName LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 170
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Document: ' + pd.DocumentName AS Subtitle
			,lp.IdListing AS Id
		FROM PrintDocuments pd WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
		INNER JOIN #idappuser id ON pd.IdAppuser = id.idappuser
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON lp.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE pd.Active = 'Y'
			AND (
				pd.IdAppuser = @IdAppUser
				OR @IdAgent IS NULL
				)
			AND pd.DocumentName LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 526
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Document: ' + pd.DocumentName AS Subtitle
			,lp.IdListing AS Id
		FROM PrintDocuments pd WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
		INNER JOIN #idappuser id ON pd.IdAppuser = id.idappuser
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON lp.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE pd.Active = 'Y'
			AND (
				pd.IdAppuser = @IdAppUser
				OR @IdAgent IS NULL
				)
			AND pd.DocumentName LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 279
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Document: ' + pd.DocumentName AS Subtitle
			,lp.IdListing AS Id
		FROM PrintDocuments pd WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
		INNER JOIN #idappuser id ON pd.IdAppuser = id.idappuser
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON lp.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE pd.Active = 'Y'
			AND (
				pd.IdAppuser = @IdAppUser
				OR @IdAgent IS NULL
				)
			AND pd.DocumentName LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
	ELSE
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Document: ' + pd.DocumentName AS Subtitle
			,lp.IdListing AS Id
		FROM PrintDocuments pd WITH (NOLOCK)
		INNER JOIN Listing_PrintDocuments lp WITH (NOLOCK) ON pd.IdDocument = lp.IdPrintDocument
		INNER JOIN #idappuser id ON pd.IdAppuser = id.idappuser
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON lp.IdListing = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE pd.Active = 'Y'
			AND (
				pd.IdAppuser = @IdAppUser
				OR @IdAgent IS NULL
				)
			AND pd.DocumentName LIKE '%' + @SearchTerm + '%'
			AND b.DataSourceType <> 640
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsDocumentsQuickSearchResults
	TO [crm]