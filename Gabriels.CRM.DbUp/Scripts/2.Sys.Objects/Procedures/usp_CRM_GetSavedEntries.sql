SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedEntries') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetSavedEntries
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedEntries] @IdUser INT
	,@IdWebsite INT = NULL
	,@EntryType VARCHAR(50) -- 'Listing' or 'Search'
AS
BEGIN
	--08/31/15: Adjust dates with UTC offset for display
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	SELECT TOP 1 @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccountPrimary
	FROM dbo.Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	SELECT ISNULL(Channel, '') AS Channel
		,ISNULL(CallString, '') AS CallString
		,DateCreated = CONVERT(VARCHAR, DateCreated, 20)
		,ISNULL(Title, '') AS Title
		,LastModified = DateCreated
		,CASE 
			WHEN IsAlert = 0
				THEN 'N'
			ELSE 'Y'
			END AS 'IsAlert'
		,AlertType
		,SearchLocation
		,CASE 
			WHEN ISNULL(CallString, '') LIKE '526-l%'
				OR ISNULL(CallString, '') LIKE '510-l%'
				OR ISNULL(CallString, '') LIKE '512-l%'
				OR ISNULL(CallString, '') LIKE '527-l%'
				OR ISNULL(CallString, '') LIKE '591-l%'
				OR ISNULL(CallString, '') LIKE '593-l%'
				OR ISNULL(CallString, '') LIKE '594-l%'
				OR ISNULL(CallString, '') LIKE '595-l%'
				OR ISNULL(CallString, '') LIKE '611-l%'
				OR ISNULL(CallString, '') LIKE '612-l%'
				THEN 'http://www.elliman.com/' + dbo.udf_CRM_GetListing_IdMLS(CallString)
			ELSE dbo.udf_CRM_GetListingUrl_IdListing(CallString, 'url')
			END AS SeoURL
	FROM dbo.vw_Personalization_Saved_Searches_Listings
	WHERE IdUser = @IdUser
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
		AND MarkToDelete = 0
		AND EntryType = @EntryType
	
	UNION
	
	SELECT 'sales'
		,CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing
		,ReportDate
		,ISNULL(b.Title, '')
		,ReportDate
		,'' AS 'IsAlert'
		,''
		,''
		,CASE 
			WHEN ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '526-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '510-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '512-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '527-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '591-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '593-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '594-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '595-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '611-l%'
				OR ISNULL(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, '') LIKE '612-l%'
				THEN 'httt://www.elliman.com/' + dbo.udf_CRM_GetListing_IdMLS(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing)
			ELSE dbo.udf_CRM_GetListingUrl_IdListing(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, 'url')
			END AS SeoURL
	FROM dbo.Cache_MyPortfolio_ListingImpression a
	LEFT JOIN dbo.RecordLookup b ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.IdRecord
	WHERE IdUser = @IdUser
		AND @EntryType = 'Listing'
	ORDER BY DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSavedEntries
	TO [crm]