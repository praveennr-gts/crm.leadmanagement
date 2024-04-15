IF (OBJECT_ID('usp_CRM_GetInactiveEnterListings') IS NOT NULL)
BEGIN
	DROP PROCEDURE usp_CRM_GetInactiveEnterListings
END
GO

IF (OBJECT_ID('usp_CRM_GetInactiveEnterListingBySearchTerm') IS NOT NULL)
BEGIN
	DROP PROCEDURE usp_CRM_GetInactiveEnterListingBySearchTerm
END
GO

