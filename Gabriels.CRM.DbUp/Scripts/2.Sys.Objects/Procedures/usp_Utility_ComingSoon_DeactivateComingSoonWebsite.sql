SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_DeactivateComingSoonWebsite') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_DeactivateComingSoonWebsite
GO

CREATE PROCEDURE usp_Utility_ComingSoon_DeactivateComingSoonWebsite @IdPocketListing INT
AS
BEGIN
	DECLARE @WebsiteUrl VARCHAR(500)
		,@ListingDetailsUrl VARCHAR(500)
		,@PocketListingUrl VARCHAR(500)
		,@ClientUrl VARCHAR(500)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdListing VARCHAR(30)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM Listing_PocketListing
	WHERE IdPocketListing = @IdPocketListing

	SELECT @IdListing = IdListing
	FROM Listing_PropertyWebsite_ComingSoon
	WHERE IdPocketListing = @IdPocketListing

	IF @IdAccountGroup NOT IN (
			10
			,170
			)
		SELECT @ClientUrl = WebsiteUrl
		FROM Configuration_AccountGroupCRMUrlAssociation
		WHERE IdAccountGroup = @IdAccountGroup
	ELSE
		SELECT @ClientUrl = WebsiteUrl
		FROM Configuration_AccountGroupCRMUrlAssociation
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

	SELECT @WebsiteUrl = ISNULL(DedicatedDomain, WebsiteUrl)
	FROM Listing_PropertyWebsite_ComingSoon
	WHERE IdPocketListing = @IdPocketListing

	IF ISNULL(@IdListing, '') <> ''
		SET @ListingDetailsUrl = @ClientUrl + '/ListingDetail/' + @IdListing
		
	SET @PocketListingUrl = @ClientUrl + '/PocketListingDetail/' + Convert(VARCHAR, @IdPocketListing)

	UPDATE Listing_PropertyWebsite_ComingSoon
	SET ProcessStatus = - 10
	WHERE IdPocketListing = @IdPocketListing

	UPDATE PropertyWebsiteRequest_ComingSoon
	SET ProcessStatus = - 10
	WHERE IdPocketListing = @IdPocketListing

	SELECT COALESCE(@WebsiteUrl, @ListingDetailsUrl, @PocketListingUrl) AS RedirectUrl
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_DeactivateComingSoonWebsite
	TO [crm]