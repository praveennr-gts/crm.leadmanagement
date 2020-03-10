SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetSavedListings
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedListings] @IdLead INT
	,@IdWebsite INT = NULL
AS
BEGIN
	DECLARE @IdUser INT
		,@WebSiteUrl VARCHAR(200)

	SELECT @IdUser = IdUser
	FROM Lead WITH (NOLOCK)
	WHERE IdLead = @IdLead

	SELECT @WebSiteUrl = 'http://' + Websiteurl + '/'
	FROM vw_CMS_WebsiteURLsPerId
	WHERE IdWebsite = @IdWebsite

	SELECT ISNULL(Channel, '') AS Channel
		,ISNULL(Title, '') AS Title
		,1 AS IsSaved
		,IsAlert
		,ISNULL(CallString, '') AS CallString
		,SeoURL =CASE 
					WHEN CallString LIKE '%-%'
						THEN CASE 
								WHEN ISNUMERIC(LEFT(CallString, CHARINDEX('-', CallString) - 1)) = 1
									THEN dbo.udf_CRM_GetListingUrl_IdListing(CallString, 'url')
								ELSE @WebSiteUrl + 'id/' + CallString
								END
					END
		,DateCreated = CONVERT(VARCHAR, DateCreated, 20)
		,SearchLocation
	FROM dbo.vw_Personalization_Saved_Searches_Listings
	WHERE IdUser = @IdUser
		AND @IdUser <> 0
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
		AND MarkToDelete = 0
		AND EntryType = 'Listing'
	
	UNION
	
	SELECT 'sales' AS Channel
		,ISNULL(b.Title, '') AS Title
		,0 AS IsSaved
		,0 AS IsAlert
		,CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing AS CallString
		,SeoURL = CASE 
			WHEN CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '526-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '510-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '512-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '527-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '591-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '593-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '594-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '595-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '611-l%'
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '612-l%'
				THEN 'http://www.elliman.com/' + dbo.udf_CRM_GetListing_IdMLS(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing)
			ELSE CASE 
					WHEN CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '%-%'
						THEN CASE 
								WHEN ISNUMERIC(LEFT(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, CHARINDEX('-', CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing) - 1)) = 1
									THEN dbo.udf_CRM_GetListingUrl_IdListing(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, 'url')
								ELSE @WebSiteUrl + 'id/' + CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing
								END
					END
			END
		,ReportDate AS DateCreated
		,'' AS SearchLocation
	FROM dbo.Cache_MyPortfolio_ListingImpression a
	LEFT JOIN dbo.RecordLookup b ON CAST(@IdWebsite AS VARCHAR) + '-l-' + a.IdListing = b.IdRecord
	WHERE IdUser = @IdUser
		AND @IdUser <> 0
	ORDER BY DateCreated DESC
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSavedListings
	TO [crm]