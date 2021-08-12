SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsiteRequests') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsiteRequests
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteRequests]
AS
BEGIN
	SELECT Distinct LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) AS IdWebsite
		,a.*
		,b.IdAppUserContext
		,c.WebsiteUrl
	FROM PropertyWebsiteRequest a
	Inner Join AppUser_Contexts b
	On a.IdAppUser=b.IdAppUser
	Inner Join Listing_PropertyWebsite c
	ON a.IdPropertyWebsite = c.IdPropertyWebsite
	WHERE a.ProcessStatus = 0
	AND b.IsDefault = 1
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteRequests
	TO [crm]