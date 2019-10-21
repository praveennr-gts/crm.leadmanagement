SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsiteListingInformation') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsiteListingInformation
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteListingInformation] @listingWebsiteUrl VARCHAR(MAX)
AS
BEGIN
	SELECT *
	FROM dbo.Listing_PropertyWebsite
	WHERE WebsiteUrl = @listingWebsiteUrl
		OR DedicatedDomain = @listingWebsiteUrl;
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteListingInformation
	TO [crm]