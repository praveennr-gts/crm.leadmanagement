SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListings_Amenities] @IdListing NVARCHAR(100) = NULL
AS
BEGIN
	IF ISNULL(@IdListing, '') <> ''
	BEGIN
		IF EXISTS (
				SELECT TOP 1 1
				FROM EnterListings_ManuallyEntered_Amenities
				WHERE IdListing = @IdListing
				)
		BEGIN
			SELECT IdType
				,IdCode AS IdAmenities
				,Title
			FROM EnterListings_ManuallyEntered_Amenities WITH (NOLOCK)
			WHERE IdListing = @IdListing
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEnterListings_Amenities
	TO [crm]