IF OBJECT_ID('usp_CRM_GetRecommendedLeadContext') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRecommendedLeadContext
GO
IF OBJECT_ID('usp_CRM_GetRecommendedListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRecommendedListings
GO
IF OBJECT_ID('usp_CRM_GetRecommendedListingComments') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRecommendedListingComments
GO
IF OBJECT_ID('usp_CRM_AppendRecommendedListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_AppendRecommendedListings
GO
IF OBJECT_ID('usp_CRM_AppendRecommendedListingComment') IS NOT NULL
	DROP PROCEDURE usp_CRM_AppendRecommendedListingComment
GO
IF OBJECT_ID('usp_CRM_UpdateRecommendedListingStatus') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateRecommendedListingStatus
GO


