SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetSavedSearches') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetSavedSearches
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetSavedSearches] @IdLead INT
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
		,SeoURL = @WebSiteUrl + CallString
		,DateCreated = CONVERT(VARCHAR, DateCreated, 20)
		,SearchLocation
	FROM dbo.vw_Personalization_Saved_Searches_Listings WITH (NOLOCK)
	WHERE IdUser = @IdUser
		AND @IdUser <> 0
		AND (Idwebsite = ISNULL(@IdWebsite, IdWebsite)
			OR Idwebsite IN (
				SELECT RegionIdWebsite
				FROM Configuration_CorpRegionWebsiteMapping
				WHERE CorpIdWebsite = @IdWebsite
				)
			)
		AND MarkToDelete = 0
		AND EntryType = 'Search'
	ORDER BY DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSavedSearches
	TO [crm]