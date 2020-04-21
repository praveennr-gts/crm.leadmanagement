SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsites') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsites
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsites] @IdWebsite INT
	,@LastRunTime DATETIME = NULL
AS
BEGIN
	SELECT WebsiteUrl
		,IdListing
		,ISNULL(DedicatedDomain, '') AS DedicatedDomain
		,DateCreated
		,NULLIF(RedirectURL, '') AS RedirectURL
		,ISNULL(IdTemplate, '') AS IdTemplate
	FROM Listing_PropertyWebsite
	WHERE LEFT(IdListing, charindex('-', idlisting) - 1) IN (
			SELECT DISTINCT ClientIdWebSite
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdWebSite = @IdWebsite
			)
		AND ProcessStatus = 1
		AND DateExpired > Getdate()
		AND (
			@LastRunTime IS NULL
			OR RenewedDate > cast(@LastRunTime AS DATETIME)
			OR DateCreated > cast(@LastRunTime AS DATETIME)
			)
		AND IdListing LIKE '%-%';
END
GO

GRANT EXEC
	ON [dbo].[usp_Utility_GetPropertyWebsites]
	TO [crm]