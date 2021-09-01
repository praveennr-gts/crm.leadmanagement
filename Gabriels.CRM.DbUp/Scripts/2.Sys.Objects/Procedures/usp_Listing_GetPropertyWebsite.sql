SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_GetPropertyWebsite] @IdListing VARCHAR(50)
AS
BEGIN
	SELECT a.IdPropertyWebsite
		,a.WebsiteUrl
		,a.DedicatedDomain
		,a.Username
		,a.Password
		,a.DateCreated
		,a.IdTemplate
		,b.IdRequest
		,b.DateCreated
		,a.ProcessStatus
		,b.ResponseLog
		,a.DateExpired
		,a.RenewedDate
	FROM dbo.Listing_PropertyWebsite a
	LEFT JOIN (
		SELECT TOP 1 *
		FROM PropertyWebsiteRequest WITH (NOLOCK)
		WHERE IdLIsting = @IdListing
		ORDER BY IdRequest DESC
		) b ON a.IdListing = b.IdListing
	WHERE REPLACE(a.IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
		OR a.IdListing = @IdListing
END

GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPropertyWebsite
	TO [crm]