SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetMarketingAutomationListings') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetMarketingAutomationListings
GO

CREATE  PROCEDURE [dbo].[usp_CRM_GetMarketingAutomationListings] @IdWebsite INT = NULL
AS
BEGIN
	SELECT IdListing
		,1 AS MarketingAutomationType
	FROM MarketingAutomation_Listings
	WHERE Convert(DATE, NewListing_TriggeredDate) = Convert(DATE, GetDate())
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
	
	UNION ALL
	
	SELECT IdListing
		,2 AS MarketingAutomationType
	FROM MarketingAutomation_Listings
	WHERE Convert(DATE, OpenHouse_TriggeredDate) = Convert(DATE, GetDate())
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
	
	UNION ALL
	
	SELECT IdListing
		,3 AS MarketingAutomationType
	FROM MarketingAutomation_Listings
	WHERE Convert(DATE, PriceUpdated_TriggeredDate) = Convert(DATE, GetDate())
		AND IdWebsite = ISNULL(@IdWebsite, IdWebsite)
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMarketingAutomationListings
	TO [crm]