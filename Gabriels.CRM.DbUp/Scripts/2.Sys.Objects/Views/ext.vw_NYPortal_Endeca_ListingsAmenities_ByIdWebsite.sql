SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_NYPortal_Endeca_ListingsAmenities_ByIdWebsite]
AS
	SELECT		
		IdListing_Web,		
		Value
	FROM [CRM_AffinityData].[facade].[vw_NYPortal_Endeca_ListingsAmenities_ByIdWebsite];
GO


