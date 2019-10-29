SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_RefreshClientListingPortfolio') IS NOT NULL
	DROP PROCEDURE usp_Cache_RefreshClientListingPortfolio
GO

CREATE PROCEDURE [dbo].[usp_Cache_RefreshClientListingPortfolio]
AS
BEGIN
	SELECT a.*
	INTO #Lead
	FROM dbo.Lead a WITH (NOLOCK) INNER JOIN Contact C WITH(NOLOCK) ON a.IdContact = C.IdContact
	WHERE C.IdContactStatus > 0

	SELECT IdLead
		,dbo.udf_CRM_GetContactListingsCount(a.IdLead) AS ContactListingsCount
		,ISNULL(dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Listing', NULL), 0) AS SavedListingsCount
		,ISNULL(dbo.udf_CRM_SavedEntryCount(a.IdUser, a.IdWebsite, 'Search', NULL), 0) AS SavedSearchesCount
		,dbo.udf_CRM_GetListingSearchCount(a.IdLead) AS ListingSearchesCount
	INTO #TMP_ClientListingPortfolioCount
	FROM #Lead a WITH (NOLOCK)

	TRUNCATE TABLE dbo.Cache_ClientListingPortfolioCount

	INSERT INTO dbo.Cache_ClientListingPortfolioCount (
		IdLead
		,ContactListingsCount
		,SavedListingsCount
		,SavedSearchesCount
		,ListingSearchesCount
		)
	SELECT IdLead
		,ContactListingsCount
		,SavedListingsCount
		,SavedSearchesCount
		,ListingSearchesCount
	FROM #TMP_ClientListingPortfolioCount
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_RefreshClientListingPortfolio
	TO [crm]