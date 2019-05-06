SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsiteInformation') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsiteInformation
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteInformation] @websiteurl VARCHAR(MAX)
	,@isPocketListing BIT = 0
AS
BEGIN
	IF @isPocketListing = 0
	BEGIN
		SELECT IdListing
		FROM dbo.Listing_PropertyWebsite
		WHERE WebsiteUrl = @websiteurl
	END
	ELSE
	BEGIN
		SELECT IdComingSoonPropertyWebsite
			,ProcessStatus
			,RedirectUrl
		FROM dbo.Listing_PropertyWebsite_ComingSoon
		WHERE WebsiteUrl = @websiteurl
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteInformation
	TO [crm]