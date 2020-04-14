SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Report_ListingImpressions_Yearly') IS NOT NULL
	DROP VIEW vw_Report_ListingImpressions_Yearly
GO
CREATE VIEW [dbo].[vw_Report_ListingImpressions_Yearly]
AS

	SELECT
		IdAccountGroup, IdWebsite, IdAccount, IdListing, ReportDate, ListingType, AddrDisplay, ResultPageView_Count,
		DetailPageView_Count, ClickThroughListingDetail_Count, ClickResultPageView_Percent
	FROM [172.20.29.29].RE_SIR_Reports.dbo.Report_ListingLevel_Impressions_Yearly WITH(NOLOCK)

		UNION

	SELECT
		IdAccountGroup, IdWebsite, IdAccount, IdListing, ReportDate, ListingType, AddrDisplay, ResultPageView_Count,
		DetailPageView_Count, ClickThroughListingDetail_Count, ClickResultPageView_Percent
	FROM [172.20.29.29].RE_CIRE_Reports.dbo.Report_ListingLevel_Impressions_Yearly WITH(NOLOCK)

		UNION

	SELECT
		IdAccountGroup, IdWebsite, IdAccount, IdListing, ReportDate, ListingType, AddrDisplay, ResultPageView_Count,
		DetailPageView_Count, ClickThroughListingDetail_Count, ClickResultPageView_Percent
	FROM [172.20.29.29].RE_RENO_CMS_Reports.dbo.Report_ListingLevel_Impressions_Yearly WITH(NOLOCK)

GO

