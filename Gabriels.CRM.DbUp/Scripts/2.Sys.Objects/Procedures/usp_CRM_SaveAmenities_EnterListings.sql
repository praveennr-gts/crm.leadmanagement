SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveAmenities_EnterListings] @IdAccountGroup INT
	,@IdAccount INT
	,@IdListing NVARCHAR(100)
	,@Amenities AmenitiesTVP READONLY
AS
BEGIN

	DELETE
	FROM EnterListings_ManuallyEntered_Amenities
	WHERE IdListing = @IdListing

	INSERT INTO EnterListings_ManuallyEntered_Amenities (
		IdAccountGroup
		,IdAccount
		,IdListing
		,IdCode
		,IdType
		,Title
		)
	SELECT @IdAccountGroup
		,@IdAccount
		,@IdListing
		,IdAmenities
		,IdType
		,Title
	FROM @Amenities
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveAmenities_EnterListings
	TO [crm]