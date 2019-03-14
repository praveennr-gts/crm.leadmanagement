SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_ComingSoon_MatchActiveListing') IS NOT NULL
	DROP PROCEDURE usp_Listing_ComingSoon_MatchActiveListing
GO

CREATE PROCEDURE usp_Listing_ComingSoon_MatchActiveListing @IdPocketListing INT
	,@IdListing VARCHAR(30)
	,@IdAppUser INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT 1
			FROM Listing_PocketListingMatch
			WHERE IdPocketListing = @IdPocketListing
			)
		INSERT INTO Listing_PocketListingMatch (
			IdListing
			,IdPocketListing
			,IdAppUser
			,DateMatched
			)
		SELECT @IdListing
			,@IdPocketListing
			,@IdAppUser
			,Getdate()
	ELSE
		UPDATE Listing_PocketListingMatch
		SET IdListing = @IdListing
			,IdAppUser = @IdAppUser
			,DateMatched = Getdate()
		WHERE IdPocketListing = @IdPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ComingSoon_MatchActiveListing
	TO [crm]