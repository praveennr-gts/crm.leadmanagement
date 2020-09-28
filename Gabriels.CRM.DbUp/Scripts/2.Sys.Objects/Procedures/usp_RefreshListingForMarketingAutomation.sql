SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_RefreshListingForMarketingAutomation') IS NOT NULL
BEGIN
	DROP PROCEDURE usp_RefreshListingForMarketingAutomation
END
GO

CREATE PROCEDURE [dbo].[usp_RefreshListingForMarketingAutomation]
AS
BEGIN
	INSERT INTO MarketingAutomation_ListingsRefresh (
		IdListing
		,IdWebsite
		,ListingMarketingAutomationType
		,IdAgents
		,ListingAddressDisplay
		,PrimaryIdAgent
		)
	SELECT a.IdListing_Web
		,a.idwebsite
		,1
		,c.value ----,SUBSTRING(ltrim(c.value+'^'), 1, charindex('^', ltrim(c.value+'^'), 1) -1)
		,ISNULL(b.Address, b.AddrDisplay)
		,SUBSTRING(ltrim(c.value + '^'), 1, charindex('^', ltrim(c.value + '^'), 1) - 1)
	FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
	INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b ON a.IdListing = b.IdListing
	INNER JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] c ON a.IdListing_Web = c.IdListing_Web
		AND c.FieldName = 'IdAgents'
	INNER JOIN Configuration_Website_Settings d ON a.IdWebsite = d.IdWebsite
	WHERE b.DataSourceType = 640
		AND b.Daysonmarket IN (1)
		AND a.idwebsite NOT IN (
			10
			,180
			)
		AND d.ListingMarketingAutomation = 1
	
	UNION
	
	SELECT a.IdListing_Web
		,a.idwebsite
		,2
		,c.value
		,ISNULL(b.AddrDisplay, b.Address)
		,SUBSTRING(ltrim(c.value + '^'), 1, charindex('^', ltrim(c.value + '^'), 1) - 1)
	FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
	INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b ON a.IdListing = b.IdListing
	INNER JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] c ON a.IdListing_Web = c.IdListing_Web
		AND c.FieldName = 'IdAgents'
	INNER JOIN Configuration_Website_Settings d WITH (NOLOCK) ON a.IdWebsite = d.IdWebsite
	WHERE b.DataSourceType = 640
		AND a.idwebsite NOT IN (
			10
			,180
			)
		AND Convert(DATE, OpenHouse1date) = convert(DATE, getdate())
		AND d.ListingMarketingAutomation = 1
	
	UNION
	
	SELECT a.IdListing_Web
		,a.idwebsite
		,3
		,c.value
		,ISNULL(b.AddrDisplay, b.Address)
		,SUBSTRING(ltrim(c.value + '^'), 1, charindex('^', ltrim(c.value + '^'), 1) - 1)
	FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a
	INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b ON a.IdListing = b.IdListing
	INNER JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] c ON a.IdListing_Web = c.IdListing_Web
		AND c.FieldName = 'IdAgents'
	INNER JOIN Configuration_Website_Settings d ON a.IdWebsite = d.IdWebsite
	WHERE b.DataSourceType = 640
		AND a.idwebsite NOT IN (
			10
			,180
			)
		AND PriceChangeflag = 'Y'
		AND convert(DATE, Left(Stuff(PriceHistory + '^', 1, CHARINDEX('^', PriceHistory + '^'), ''), CharIndex('^', Stuff(PriceHistory + '^', 1, CHARINDEX('^', PriceHistory + '^'), '')) - 1)) = convert(DATE, getdate())
		AND DollarChangeLatest < 0
		AND d.ListingMarketingAutomation = 1

	INSERT INTO MkListingAutomation (
		IdWebsite
		,IdListing
		,ListingAddressDisplay
		,IdAgent
		,IdAutomationType
		,ProcessStatus
		,DateCreated
		)
	SELECT a.IdWebsite
		,a.IdListing
		,ISNULL(a.ListingAddressDisplay, '')
		,substring(PrimaryIdAgent, CHARINDEX('-', PrimaryIdAgent, CHARINDEX('-', PrimaryIdAgent) + 1) + 1, len(PrimaryIdAgent))
		,ListingMarketingAutomationType
		,0
		,a.DateAdded
	FROM MarketingAutomation_ListingsRefresh a
	INNER JOIN Configuration_Website_Settings b ON a.IdWebsite = b.IdWebsite
		AND b.ListingMarketingAutomation = 1
	INNER JOIN AppUser_Contexts ap ON ap.IdAgent = substring(PrimaryIdAgent, CHARINDEX('-', PrimaryIdAgent, CHARINDEX('-', PrimaryIdAgent) + 1) + 1, len(PrimaryIdAgent))
	LEFT JOIN MkListingAutomation c ON a.IdListing = c.IdListing
		AND a.ListingMarketingAutomationType = c.IdAutomationType
	WHERE Convert(DATE, a.DateAdded) = Convert(DATE, getdate())
		AND c.IdListing IS NULL
END
GO

GRANT EXEC
	ON usp_RefreshListingForMarketingAutomation
	TO [crm]