SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListings_Amenities] @IdListing NVARCHAR(100) = NULL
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
				,Code AS IdAmenities
				,Title
				,CASE 
					WHEN B.IdCode IS NOT NULL
						THEN 1
					ELSE 0
					END AS IsActive
			FROM CRM_AffinityData.dbo.Switchboard A WITH (NOLOCK)
			LEFT JOIN EnterListings_ManuallyEntered_Amenities B WITH (NOLOCK) ON A.Code = B.IdCode
				AND B.IdListing = @IdListing
			WHERE A.IsAmenity = 1
				AND A.IdType <> 0
		END
		ELSE IF EXISTS (
				SELECT TOP 1 1
				FROM EnterListings_ManuallyEntered_Amenities
				WHERE IdListing = @IdListing
				)
		BEGIN
			SELECT IdType
				,Code AS IdAmenities
				,Title
				,CASE 
					WHEN B.IdCode IS NOT NULL
						THEN 1
					ELSE 0
					END AS IsActive
			FROM CRM_AffinityData.dbo.Switchboard A WITH (NOLOCK)
			LEFT JOIN EnterListings_Edited_Amenities B WITH (NOLOCK) ON A.Code = B.IdCode
				AND B.IdListing = @IdListing
			WHERE A.IsAmenity = 1
				AND A.IdType <> 0
		END
		ELSE
		BEGIN
			SELECT IdType
				,Code AS IdAmenities
				,Title
				,CASE 
					WHEN B.Value IS NOT NULL
						THEN 1
					ELSE 0
					END AS IsActive
			FROM CRM_AffinityData.dbo.Switchboard A WITH (NOLOCK)
			LEFT JOIN CRM_AffinityData.crm.CityHomes_Endeca_ListingsAmenities_ByIdWebsite B WITH (NOLOCK) ON A.Code = B.Value
			WHERE A.IsAmenity = 1
				AND A.IdType <> 0
		END
	END
	ELSE
	BEGIN
		SELECT IdType
			,Code AS IdAmenities
			,Title
			,0 AS IsActive
		FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
		WHERE IsAmenity = 1
			AND IdType <> 0
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetEnterListings_Amenities]
	TO [crm]