SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults @IdAppUser INT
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
			,'Additional Doc:' + fp.FileName AS Subtitle
			,fp.IdSource AS Id
		FROM File_Protected fp WITH (NOLOCK)
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON fp.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE fp.Active = 'Y'
			AND (
				fp.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND fp.FileName LIKE '%' + @SearchTerm + '%'
			AND fp.IdAccountGroup = @IdAccountGroup
			AND (
				fp.IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 170
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Additional Doc:' + fp.FileName AS Subtitle
			,fp.IdSource AS Id
		FROM File_Protected fp WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON fp.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE fp.Active = 'Y'
			AND (
				fp.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND fp.FileName LIKE '%' + @SearchTerm + '%'
			AND fp.IdAccountGroup = @IdAccountGroup
			AND (
				fp.IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 526
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Additional Doc:' + fp.FileName AS Subtitle
			,fp.IdSource AS Id
		FROM File_Protected fp WITH (NOLOCK)
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON fp.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE fp.Active = 'Y'
			AND (
				fp.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND fp.FileName LIKE '%' + @SearchTerm + '%'
			AND fp.IdAccountGroup = @IdAccountGroup
			AND (
				fp.IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND b.DataSourceType <> 640
	ELSE IF @IdAccountGroup = 279
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Additional Doc:' + fp.FileName AS Subtitle
			,fp.IdSource AS Id
		FROM File_Protected fp WITH (NOLOCK)
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON fp.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE fp.Active = 'Y'
			AND (
				fp.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND fp.FileName LIKE '%' + @SearchTerm + '%'
			AND fp.IdAccountGroup = @IdAccountGroup
			AND (
				fp.IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND b.DataSourceType <> 640
	ELSE
		SELECT TOP (@ResultCount) (
				CASE 
					WHEN ISNULL(Address, '') = ''
						THEN ''
					ELSE Address + ', '
					END
				) + SUBSTRING(AddrCity, 0, CHARINDEX(':', AddrCity)) + ', ' + AddrStateAbbr + ', ' + AddrZip AS Title
			,'Additional Doc:' + fp.FileName AS Subtitle
			,fp.IdSource AS Id
		FROM File_Protected fp WITH (NOLOCK)
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK) ON fp.idsource = a.IdListing_Web
			AND a.IdWebsite = @IdWebsite
		LEFT JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		WHERE fp.Active = 'Y'
			AND (
				fp.IdAgent = @IdAgent
				OR @IdAgent IS NULL
				)
			AND fp.FileName LIKE '%' + @SearchTerm + '%'
			AND fp.IdAccountGroup = @IdAccountGroup
			AND (
				fp.IdAccount = @IdAccount
				OR @IdAccount = 0
				)
			AND b.DataSourceType <> 640
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSListingsAdditionalDocsQuickSearchResults
	TO [crm]