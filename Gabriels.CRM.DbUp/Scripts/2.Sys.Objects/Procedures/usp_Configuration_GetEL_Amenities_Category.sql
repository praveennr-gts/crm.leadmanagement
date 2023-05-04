SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Configuration_GetEL_Amenities_Category]
AS
BEGIN
	SELECT Code AS IdType
		,Title
	FROM CRM_AffinityData.dbo.Switchboard WITH (NOLOCK)
	WHERE IsAmenity = 1
		AND IdType = 0
END
GO

GRANT EXEC
	ON [dbo].[usp_Configuration_GetEL_Amenities_Category]
	TO [crm]