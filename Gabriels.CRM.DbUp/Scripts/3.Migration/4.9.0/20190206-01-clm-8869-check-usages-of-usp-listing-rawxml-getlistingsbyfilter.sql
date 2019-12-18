USE [$ListingsDatabase$]
GO
IF OBJECT_ID('[dbo].usp_Listing_RawXML_GetListingsByFilter') IS NOT NULL
	DROP PROCEDURE [dbo].usp_Listing_RawXML_GetListingsByFilter
GO
