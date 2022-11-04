SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetEnterListings_Amenities] @IdListing NVARCHAR(100) = NULL
AS
BEGIN
	SELECT IdType
		,Code
		,Title
		,CASE 
			WHEN B.IdCode IS NOT NULL
				THEN 1
			WHEN C.IdCode IS NOT NULL
				THEN 1
			ELSE 0
			END AS IsActive
	FROM CRM_AffinityData.dbo.Switchboard A WITH (NOLOCK)
	LEFT JOIN EnterListings_ManuallyEntered_Amenities B WITH (NOLOCK) ON A.Code = B.IdCode
		AND B.IdListing = @IdListing
	LEFT JOIN EnterListings_Edited_Amenities C WITH (NOLOCK) ON A.Code = C.IdCode
		AND C.IdListing = @IdListing
	WHERE A.IsAmenity = 1
		AND A.IdType <> 0
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetEnterListings_Amenities]
	TO [crm]