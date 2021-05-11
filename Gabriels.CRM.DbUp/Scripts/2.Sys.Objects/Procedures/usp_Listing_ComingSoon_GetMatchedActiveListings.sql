SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_ComingSoon_GetMatchedActiveListings] @IdPocketListing INT
AS
BEGIN
	SELECT Idlisting
		,a.Address
	FROM [$ListingsDatabase$].dbo.DP_DouglasElliman_Listings a
	INNER JOIN Listing_PocketListing b ON a.Address = b.Address
		AND a.AddrCity = b.AddrCity
		AND a.StateAbbr = b.AddrState
		AND a.zip = b.AddrZip
		AND a.CountryAbbr = b.AddrCountry
	WHERE b.IdPocketListing = @IdPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ComingSoon_GetMatchedActiveListings
	TO [crm]
