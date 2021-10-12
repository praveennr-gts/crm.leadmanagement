SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingAmenities') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingAmenities
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingAmenities]
	@IdWebsite INT = 0
AS
BEGIN

	IF(EXISTS(SELECT 1 FROM Configuration_AmenitiesType WHERE IdWebsite = @IdWebsite))
	BEGIN
		SELECT Name
		FROM Configuration_AmenitiesType
		WHERE IdWebsite = @IdWebsite
		ORDER BY Name
	END
	ELSE
	BEGIN
		SELECT Name
		FROM Configuration_AmenitiesType
		WHERE IdWebsite = 0
		ORDER BY Name
	END	
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_GetListingAmenities
	TO [crm]

