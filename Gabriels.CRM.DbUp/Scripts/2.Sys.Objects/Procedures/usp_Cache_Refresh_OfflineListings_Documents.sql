SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Cache_Refresh_OfflineListings_Documents') IS NOT NULL
	DROP PROCEDURE usp_Cache_Refresh_OfflineListings_Documents
GO

CREATE PROCEDURE [dbo].usp_Cache_Refresh_OfflineListings_Documents
AS
BEGIN
	SELECT IdListing_Web
	INTO #Offline_Listings
	FROM OPENQUERY([10.80.0.179], 'SELECT IdListing_Web FROM RE_SIR_OfflineListings.dbo.Endeca_ListingsByIdWebsite')

	SELECT IdEmailTemplate
		,IdListing
	INTO #Offline_Listings_Documents
	FROM EmailTemplate
	WHERE AdditionalData LIKE '%' + IdListing + '-offline%'
		AND Active = 'Y'

	DELETE OLD
	FROM #Offline_Listings_Documents OLD
	INNER JOIN #Offline_Listings OL ON OL.IdListing_Web = OLD.IdListing	

	UPDATE ET
	SET ET.AdditionalData = REPLACE(ET.AdditionalData, ET.IdListing + '-offline', ET.IdListing + '-active')
	FROM EmailTemplate ET
	INNER JOIN #Offline_Listings_Documents OLD ON ET.IdEmailTemplate = OLD.IdEmailTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_Cache_Refresh_OfflineListings_Documents
	TO [crm]