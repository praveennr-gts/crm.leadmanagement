SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveAmenities_EnterListings] @IdAccountGroup INT
	,@IdAccount INT
	,@IdListing NVARCHAR(100) = NULL
	,@IdMLS NVARCHAR(100) = NULL
	,@IdCode VARCHAR(MAX)
AS
BEGIN
	IF ISNULL(@IdListing, '') = ''
	BEGIN
		DELETE
		FROM EnterListings_ManuallyEntered_Amenities
		WHERE IdListing = @IdMLS

		INSERT INTO EnterListings_ManuallyEntered_Amenities (
			IdAccountGroup
			,IdAccount
			,IdListing
			,IdCode
			)
		SELECT @IdAccountGroup
			,@IdAccount
			,@IdMLS
			,[value]
		FROM STRING_SPLIT(@IdCode, ',')
	END
	ELSE
	BEGIN
		DELETE
		FROM EnterListings_Edited_Amenities
		WHERE IdListing = @IdListing

		INSERT INTO EnterListings_Edited_Amenities (
			IdAccountGroup
			,IdAccount
			,IdListing
			,IdCode
			)
		SELECT @IdAccountGroup
			,@IdAccount
			,@IdListing
			,[value]
		FROM STRING_SPLIT(@IdCode, ',')
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SaveAmenities_EnterListings]
	TO [crm]