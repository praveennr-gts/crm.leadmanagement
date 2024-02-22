SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CheckIfPropertyWebsiteIsAvailableForListings] @IdListings NVarCharTVP READONLY
AS
BEGIN
	SELECT a.[Value] AS IdListing
		,b.Datecreated
	FROM @IdListings a
	INNER JOIN Listing_PropertyWebsite b WITH (NOLOCK) ON a.[Value] = REPLACE(b.IdListing, '-offline', '')
	WHERE b.ProcessStatus = 1
		AND b.DateExpired > GETDATE()
	ORDER BY b.Datecreated
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckIfPropertyWebsiteIsAvailableForListings
	TO [crm]