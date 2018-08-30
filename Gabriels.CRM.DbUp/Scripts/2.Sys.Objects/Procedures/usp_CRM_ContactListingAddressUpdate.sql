SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ContactListingAddressUpdate') IS NOT NULL
	DROP PROCEDURE usp_CRM_ContactListingAddressUpdate
GO

CREATE PROCEDURE [dbo].[usp_CRM_ContactListingAddressUpdate] @IdContact INT
	,@IdAccountGroup INT
	,@IdWebsite INT
AS
BEGIN
	IF @IdAccountGroup = 10
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
			,c.STATE = Left(b.AddrState, CHARINDEX(':', b.AddrState) - 1)
			,c.City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,c.Zip = b.AddrZip
		FROM [10.80.0.161].RE_SIR.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		INNER JOIN [10.80.0.161].RE_SIR.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN ContactListings c WITH (NOLOCK) ON a.Idlisting_Web = c.IdListing
		WHERE a.IdWebsite = @IdWebsite
			AND C.Idcontact = @IdContact
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
			,c.STATE = Left(b.AddrState, CHARINDEX(':', b.AddrState) - 1)
			,c.City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,c.Zip = b.AddrZip
		FROM [10.80.0.126].RE_CIRE.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		INNER JOIN [10.80.0.126].RE_CIRE.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN ContactListings c WITH (NOLOCK) ON a.Idlisting_Web = c.IdListing
		WHERE a.IdWebsite = @IdWebsite
			AND C.Idcontact = @IdContact
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
			,c.STATE = Left(b.AddrState, CHARINDEX(':', b.AddrState) - 1)
			,c.City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,c.Zip = b.AddrZip
		FROM [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		INNER JOIN [10.80.0.166].RE_Independent_Brokers_G2.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN ContactListings c WITH (NOLOCK) ON a.Idlisting_Web = c.IdListing
		WHERE a.IdWebsite = @IdWebsite
			AND C.Idcontact = @IdContact
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
			,c.STATE = Left(b.AddrState, CHARINDEX(':', b.AddrState) - 1)
			,c.City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,c.Zip = b.AddrZip
		FROM [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		INNER JOIN [10.80.0.127].RE_SIR_IndAffiliates_G1.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN ContactListings c WITH (NOLOCK) ON a.Idlisting_Web = c.IdListing
		WHERE a.IdWebsite = @IdWebsite
			AND C.Idcontact = @IdContact
			AND ISNULL(c.Address1, '') = ''
	END
	ELSE
	BEGIN
		UPDATE c
		SET c.Address1 = b.Address
			,c.Country = Left(b.AddrCountry, CHARINDEX(':', b.AddrCountry) - 1)
			,c.STATE = Left(b.AddrState, CHARINDEX(':', b.AddrState) - 1)
			,c.City = Left(b.AddrCity, CHARINDEX(':', b.AddrCity) - 1)
			,c.Zip = b.AddrZip
		FROM [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_ListingsByIdWebsite a WITH (NOLOCK)
		INNER JOIN [10.80.0.126].RE_Independent_Brokers.dbo.Endeca_Listings b WITH (NOLOCK) ON a.IdListing = b.IdListing
		INNER JOIN ContactListings c WITH (NOLOCK) ON a.Idlisting_Web = c.IdListing
		WHERE a.IdWebsite = @IdWebsite
			AND C.Idcontact = @IdContact
			AND ISNULL(c.Address1, '') = ''
	END
END
GO

GO

GRANT EXEC
	ON [dbo].[usp_CRM_ContactListingAddressUpdate]
	TO [crm]

