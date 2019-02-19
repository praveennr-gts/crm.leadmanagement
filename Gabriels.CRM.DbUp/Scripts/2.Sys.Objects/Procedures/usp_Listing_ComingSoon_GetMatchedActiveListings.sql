SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_ComingSoon_GetMatchedActiveListings') IS NOT NULL
	DROP PROCEDURE usp_Listing_ComingSoon_GetMatchedActiveListings
GO

CREATE PROCEDURE usp_Listing_ComingSoon_GetMatchedActiveListings @IdPocketListing INT
AS
BEGIN
	SELECT Idlisting
		,a.Address
	FROM [$ListingsDatabase$].dbo.DP_DouglasElliman_Listings a
	INNER JOIN Listing_PocketListing b ON a.Address = b.Address
		AND a.AddrCity = b.City
		AND a.StateAbbr = b.STATE
		AND a.zip = b.zipcode
		AND a.CountryAbbr = b.Country
	WHERE b.IdPocketListing = @IdPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ComingSoon_GetMatchedActiveListings
	TO [crm]