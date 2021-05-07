SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetPocketListingInformation] @idPocketListing INT
AS
BEGIN
	SELECT *
	FROM dbo.Listing_PocketListing
	WHERE IdPocketListing = @idPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPocketListingInformation
	TO [crm]