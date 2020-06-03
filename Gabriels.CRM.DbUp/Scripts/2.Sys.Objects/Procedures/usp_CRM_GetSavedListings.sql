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
		,@IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdUser = IdUser
		,@IdAccountGroup = b.IdAccountGroup
		,@IdAccount = b.IdAccount
	FROM Lead a WITH (NOLOCK)
	INNER JOIN Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	WHERE IdLead = @IdLead

	SELECT @WebSiteUrl = 'https://' + Websiteurl + '/ListingDetail/'
	FROM Configuration_AccountGroupCRMUrlAssociation
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	SELECT ISNULL(Channel, '') AS Channel
		,ISNULL(Title, '') AS Title
		,1 AS IsSaved
		,IsAlert
		,ISNULL(CallString, '') AS CallString
		,SeoURL = @WebSiteUrl + CallString
		,DateCreated = CONVERT(VARCHAR, DateCreated, 20)
		,SearchLocation
	FROM dbo.vw_Personalization_Saved_Searches_Listings
	LEFT JOIN dbo.Configuration_CorpRegionWebsiteMapping CW WITH (NOLOCK) ON CW.CorpIdWebsite = @IdWebsite
	WHERE IdUser = @IdUser
		AND @IdUser <> 0
		AND (
			IdWebsite = ISNULL(@IdWebsite, IdWebsite)
			OR IdWebsite = CW.RegionIdWebsite
			)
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
				OR CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing LIKE '170-l%'
				THEN @WebSiteUrl + dbo.udf_CRM_GetListingUrl_IdListing(CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing, 'IdListing')
			ELSE @WebSiteUrl + CAST(@IdWebsite AS VARCHAR) + '-l-' + IdListing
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