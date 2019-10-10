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
	FROM Listing_PropertyWebsite
	WHERE IdListing LIKE CAST(@IdWebsite AS VARCHAR(50)) + '-%'
		AND ProcessStatus = 1
		AND DateExpired > Getdate()
		AND (
			DateCreated > cast(@LastRunTime AS DATETIME)
			OR @LastRunTime IS NULL
			);
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsites
	TO [crm]