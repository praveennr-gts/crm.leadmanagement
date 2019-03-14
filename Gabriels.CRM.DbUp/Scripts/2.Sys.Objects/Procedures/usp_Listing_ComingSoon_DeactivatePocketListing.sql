SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_ComingSoon_DeactivatePocketListing') IS NOT NULL
	DROP PROCEDURE usp_Listing_ComingSoon_DeactivatePocketListing
GO

CREATE PROCEDURE usp_Listing_ComingSoon_DeactivatePocketListing @IdPocketListing INT
AS
BEGIN
	UPDATE Listing_PocketListing
	SET Active = 'N'
	WHERE IdPocketListing = @IdPocketListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_ComingSoon_DeactivatePocketListing
	TO [crm]