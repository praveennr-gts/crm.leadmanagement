SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCrossMarketingListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCrossMarketingListings
GO

CREATE PROCEDURE usp_CRM_GetCrossMarketingListings @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT DISTINCT a.IdCrossMarketingListing
		,IdWebsite
		,IdListing
	FROM CrossMarketing_Listings a WITH (NOLOCK)
	LEFT JOIN CrossMarketing_Listings_Users b WITH (NOLOCK) ON a.IdCrossMarketingListing = b.IdCrossMarketingListing
		AND b.IdAppUser = @IdAppUser
	WHERE a.IdWebsite = @IdWebsite
		AND (
			a.IsSharedGlobally = 1
			OR b.IdAppUser = @IdAppUser
			OR a.IdAppUser = @IdAppUser
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCrossMarketingListings
	TO [crm]
