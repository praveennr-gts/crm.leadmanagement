SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveAmenities_EnterListings] @IdAccountGroup INT
	,@IdAccount INT
	,@IdListing NVARCHAR(100)
	,@IdAmenities VARCHAR(MAX)
AS
BEGIN
	DECLARE @ProcessStatus INT

	SET @ProcessStatus = (
			SELECT ProcessStatus
			FROM EnterListings_ManuallyEntered
			WHERE IdListing = @IdListing
			)

	DELETE
	FROM EnterListings_ManuallyEntered_Amenities
	WHERE IdListing = @IdListing

	INSERT INTO EnterListings_ManuallyEntered_Amenities (
		IdAccountGroup
		,IdAccount
		,IdListing
		,IdCode
		)
	SELECT @IdAccountGroup
		,@IdAccount
		,@IdListing
		,[value]
	FROM STRING_SPLIT(@IdAmenities, ',')
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveAmenities_EnterListings
	TO [crm]