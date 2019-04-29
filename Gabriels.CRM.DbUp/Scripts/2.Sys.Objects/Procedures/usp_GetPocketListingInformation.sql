SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetPocketListingInformation') IS NOT NULL
	DROP PROCEDURE usp_GetPocketListingInformation
GO

CREATE PROCEDURE [dbo].[usp_GetPocketListingInformation] @idPocketListing INT
AS
BEGIN
	SELECT ListingInfo
	FROM dbo.Listing_PocketListing
	WHERE IdPocketListing = @idPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_GetPocketListingInformation
	TO [crm]