SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteListingInformation] @listingWebsiteUrl VARCHAR(MAX)
AS
BEGIN
	SELECT A.*
		,AC.IdAppUserContext
	FROM dbo.Listing_PropertyWebsite A
	INNER JOIN (
		SELECT IdPropertyWebsite
			,IdAppUser
			,ROW_NUMBER() OVER (
				PARTITION BY IdPropertyWebsite ORDER BY IdRequest DESC
				) AS RowNo
		FROM PropertyWebsiteRequest WITH (NOLOCK)
		) B ON A.IdPropertyWebsite = B.IdPropertyWebsite
		AND RowNo = 1
	INNER JOIN vw_AppUser_AppUserContexts AC ON AC.IdAppUser = B.IdAppUser
		AND AC.DefaultContext = 1
	WHERE WebsiteUrl = @listingWebsiteUrl
		OR DedicatedDomain = @listingWebsiteUrl;
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteListingInformation
	TO [crm]