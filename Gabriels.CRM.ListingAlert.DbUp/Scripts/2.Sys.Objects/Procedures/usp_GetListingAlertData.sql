SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetListingAlertData] @IsPocketListings BIT = 0
AS
BEGIN
	SET XACT_ABORT ON

	IF DATEPART(HOUR, GETDATE())=9
AND  NOT EXISTS(SELECT TOP 1 1 FROM Process_ListingAlert a 
INNER JOIN ListingAlert_Data b
ON a.IdCampaign =b.IdCampaign
WHERE a.IdAccountGroup<>680)
Return;

	INSERT INTO Pocket(Idpocket)
	SELECT @IsPocketListings

	IF (@IsPocketListings = 0)
	BEGIN
		SELECT DISTINCT a.idcampaign
		INTO #Top50Campaign
		FROM Process_ListingAlert a
		INNER JOIN ListingAlert_Data b ON a.IdCampaign = b.IdCampaign
			OR a.MatchListing = 0
		INNER JOIN (
			SELECT DISTINCT TOP 50 c.IdCampaign
			FROM Process_ListingAlert c
			INNER JOIN ListingAlert_Data d ON c.IdCampaign = d.IdCampaign
				OR c.MatchListing = 0
			WHERE c.IsProcessed = 0
			ORDER BY c.IdCampaign
			) RS ON a.IdCampaign = rs.IdCampaign;

		UPDATE Process_ListingAlert
		SET IsProcessed = 2
		WHERE IdCampaign IN (
				SELECT idcampaign
				FROM #Top50Campaign
				);

		SELECT a.IdCampaign
			,a.IdWebsite
			,a.WebsiteUrl
			,a.IdAccountGroup
			,CASE 
				WHEN a.IdWebsite = 279
					THEN 0
				ELSE a.IdAccount
				END AS 'IdAccount'
			,c.AccountName
			,a.IdContact
			,a.IdLead
			,a.ContactName
			,a.ContactEmail
			,a.ContactIdAgent
			,a.ContactAgentName
			,a.ContactAgentEmail
			,a.ContactAgentWebsite
			,a.CampaignCreatedby AS IdAgent
			,a.Frequency
			,b.IdListing
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND (b.Address <> b.DisplayAddress)
					THEN b.Address
				WHEN la.IdAccountGroup = 605
					AND (b.Address = b.DisplayAddress)
					THEN ''
				ELSE b.Address
				END AS 'Address'
			,CASE 
				WHEN la.IdAccountGroup = 605
					THEN ISNULL(b.AddrNeighborhood, b.AddrCity)
				WHEN la.IdAccountGroup = 680
					AND b.AddrCity = 'New York'
					THEN 'Manhattan'
				ELSE b.AddrCity
				END AS 'AddrCity'
			,b.AddrStateAbbr
			,b.AddressFormatted
			,b.AddrZip
			,b.PropertyThumbnail
			,b.Photos
			,b.NameCountryISO3
			,CASE 
				WHEN la.IdAccountGroup = 605
					THEN CAST(MONTH(OpenHouseDate) AS VARCHAR) + '/' + CAST(DAY(OpenHouseDate) AS VARCHAR)
				ELSE b.OpenHouseDate
				END AS OpenHouseDate
			,b.OpenHouseTime
			,b.Bedroom
			,b.BathsFull
			,b.BathsPartial
			,b.Price
			,b.CommentsShort
			,b.CommentsLong
			,b.PostedDaysAgo
			,b.CBSAName
			,b.AgentPhoto
			,CASE 
				WHEN a.IdWebsite = 605
					THEN 'Hamptons Daily'
				WHEN a.IdWebsite = 680
					THEN 'Homes.NYC Daily'
				WHEN ISNULL(a.ContactAgentName, '') <> ''
					THEN a.ContactAgentName
				WHEN ISNULL(b.AgentName, '') <> ''
					THEN b.AgentName
				WHEN ISNULL(a.ContactAgentName, '') = ''
					AND ISNULL(b.AgentName, '') = ''
					THEN 'Velocity CRM'
				END AS 'AgentName'
			,b.AgentTitle
			,b.AgentDesignation
			,b.AgentPhoneMobile
			,b.AgentPhonePrimary
			,b.AgentPhoneOffice
			,CASE 
				WHEN a.IdWebsite = 605
					THEN 'hamptonsdaily@hamptonsre.com'
				WHEN a.IdWebsite = 680
					THEN 'homesnycdaily@homes.nyc'
				WHEN ISNULL(a.ContactAgentEmail, '') <> ''
					THEN a.ContactAgentEmail
				WHEN ISNULL(b.AgentEmail, '') <> ''
					THEN b.AgentEmail
				WHEN ISNULL(a.ContactAgentEmail, '') = ''
					AND ISNULL(b.AgentEmail, '') = ''
					THEN 'crm@gabriels.net'
				END AS 'AgentEmail'
			,b.AgentUrl
			,CASE 
				WHEN a.IdWebsite = 453
					AND ISNULL(a.contactAgentWebsite, '') <> ''
					THEN a.contactAgentWebsite + b.ListingUrl
						----WHEN a.IdAccountGroup=526 THEN 'www.elliman.com/'+b.IdMLS  
				ELSE a.WebsiteUrl + b.ListingUrl
				END AS 'PropertyWebsiteURL'
			,la.IdTemplate
			,b.ListingType AS Source
			,Latitude
			,Longitude
			,b.AgentAddressHTML
			,CASE 
				WHEN la.IdAccountGroup = 605
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-ny-area/not-in-contract-alt/today-open-house'
				ELSE ''
				END AS 'SeeMoreLink'
			,CASE 
				WHEN la.IdAccountGroup = 605
					THEN b.DisplayAddress
				ELSE b.AddressDisplay
				END AS 'AddressDisplay'
			,b.ListingAlertType
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND cc.NoOfListings >= 50
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-ny-area/not-in-contract-alt/today-open-house'
				ELSE ''
				END AS 'SeeMoreOpenHousesUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND (
						lc1.IdCampaign IS NOT NULL
						OR lc5.IdCampaign IS NOT NULL
						)
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/price-high-sort/today-posted'
				WHEN la.IdAccountGroup = 680
					AND (
						lc1.IdCampaign IS NOT NULL
						OR lc5.IdCampaign IS NOT NULL
						)
					THEN 'https://www.homes.nyc/sales/new-york-city-ny-area/today-posted/price-high-sort'
				WHEN la.IdAccountGroup = 170
					AND cc.NoOfListings >= 50
					THEN 'https://www.christiesrealestate.com/sales/int/2000000-2000000000-price'
				ELSE ''
				END AS 'SeeMoreNewListingsUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND (
						lc2.IdCampaign IS NOT NULL
						OR lc5.IdCampaign IS NOT NULL
						OR lc6.IdCampaign IS NOT NULL
						)
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/price-high-sort/reduction-alt/pricereduced-today'
				WHEN la.IdAccountGroup = 680
					AND (
						lc2.IdCampaign IS NOT NULL
						OR lc5.IdCampaign IS NOT NULL
						OR lc6.IdCampaign IS NOT NULL
						)
					THEN 'https://www.homes.nyc/sales/new-york-city-ny-area/reduction-alt/pricereduced-today/price-high-sort'
				ELSE ''
				END AS 'SeeMorePriceReducedListingsUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND (
						lc3.IdCampaign IS NOT NULL
						OR lc6.IdCampaign IS NOT NULL
						)
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/price-high-sort/in-contract-alt/today-contracted'
				WHEN la.IdAccountGroup = 680
					AND (
						lc3.IdCampaign IS NOT NULL
						OR lc6.IdCampaign IS NOT NULL
						)
					THEN 'https://www.homes.nyc/sales/new-york-city-ny-area/today-contracted/in-contract-alt/not-available-mstatus/price-high-sort'
				ELSE ''
				END AS 'SeeMoreInContractListingsUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND (lc4.IdCampaign IS NOT NULL)
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-ny-area/not-in-contract-alt/today-sold/sold-mstatus/not-available-mstatus/price-high-sort'
				WHEN la.IdAccountGroup = 680
					AND (lc4.IdCampaign IS NOT NULL)
					THEN 'https://www.homes.nyc/sales/new-york-city-ny-area/today-sold/sold-mstatus/not-available-mstatus/price-high-sort'
				ELSE ''
				END AS 'SeeMoreSoldListingsUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND EXISTS (
						SELECT 1
						FROM ListingAlert_Data
						WHERE ListingType LIKE '%Rental%'
							AND IdCampaign = a.IdCampaign
						)
					THEN 'https://www.hamptonsre.com/rentals/the-hamptons-and-north-fork-ny-area/price-high-sort/41.176801--72.066878-40.775038--72.720222-map/not-in-contract-alt/today-open-house'
				WHEN la.IdAccountGroup = 680
					AND EXISTS (
						SELECT 1
						FROM ListingAlert_Data
						WHERE ListingType LIKE '%Rental%'
							AND IdCampaign = a.IdCampaign
						)
					THEN 'https://www.homes.nyc/rentals/manhattan-ny-usa/today-open-house'
				ELSE ''
				END AS 'SeeMoreRentalOpenHousesUrl'
			,CASE 
				WHEN la.IdAccountGroup = 605
					AND EXISTS (
						SELECT 1
						FROM ListingAlert_Data
						WHERE ListingType LIKE '%Sales%'
							AND IdCampaign = a.IdCampaign
						)
					THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/price-high-sort/41.176801--72.066878-40.775038--72.720222-map/not-in-contract-alt/today-open-house'
				WHEN la.IdAccountGroup = 680
					AND EXISTS (
						SELECT 1
						FROM ListingAlert_Data
						WHERE ListingType LIKE '%Sales%'
							AND IdCampaign = a.IdCampaign
						)
					THEN 'https://www.homes.nyc/sales/manhattan-ny-usa/today-open-house'
				ELSE ''
				END AS 'SeeMoreSalesOpenHousesUrl'
			,CASE	
				WHEN la.IdAccountGroup = 170
					AND cc.NoOfListings >= 50
					THEN ''
				ELSE ''
				END AS 'SeeMorePropertyListings'
			,la.IsAgentAlert
			,b.Agent1Name
			,b.Agent1Email
			,b.Agent1PhoneMobile
			,b.Agent1PhoneOffice
			,b.Agent2Name
			,b.Agent2Email
			,b.Agent2PhoneMobile
			,b.Agent2PhoneOffice
			,b.Agent3Name
			,b.Agent3Email
			,b.Agent3PhoneMobile
			,b.Agent3PhoneOffice
			,b.Agent4Name
			,b.Agent4Email
			,b.Agent4PhoneMobile
			,b.Agent4PhoneOffice
			,b.IdMLS
			,b.Region
			,DATENAME(month, GETDATE()) + ' ' + CAST(DAY(GETDATE()) AS VARCHAR) AS CurrentDate
			,'https://crm.christiesrealestate.net/ListingDetail/'+CAST(b.IdListing AS VARCHAR)+'?referer=mylistingmanager' AS SeoURL
			,b.UnitAptId
			,b.DecodePropertyType
			,b.SqFeetInteriorDisplay
			,b.SqFootAveragePrice
			,b.AddrNeighborhoodPrimary
			,CASE 
				WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableListingAlertsEnhancement') = 'true'
					THEN 1
				WHEN dbo.udf_CRM_GetConfigurationInfoKeyValue(Features, 'enableListingAlertsEnhancement') = 'true'
					THEN 1
				ELSE 0
				END AS EnableListingAlertsEnhancement
		INTO #TEMP
		FROM Process_ListingAlert a
		INNER JOIN ListingAlerts la ON a.IdCampaign = la.IdCampaign
		LEFT JOIN ListingAlert_Data b ON a.IdCampaign = b.IdCampaign
		LEFT JOIN (
			SELECT IdCampaign
				,COUNT(*) NoOfListings
			FROM ListingAlert_Data
			GROUP BY IdCampaign
			) cc ON a.IdCampaign = cc.IdCampaign
		INNER JOIN [ext].[vw_Cache_ParentAccounts] c ON a.IdAccountGroup = c.IdAccountGroup
			AND a.IdAccount = c.IdAccount
		INNER JOIN [ext].[vw_Configuration_Feature] vcf ON a.IdAccountgroup = vcf.IdAccountGroup
			AND (
				a.IdAccount = vcf.IdAccount
				OR vcf.IdAccount = 0
				)
		--LEFT JOIN [ext].vw_AppUser_AppUserContexts aa ON aa.IdAccountGroup = a.IdAccountGroup AND aa.IdAccount =a.IdAccount AND aa.active='Y'
		LEFT JOIN CRM.dbo.AppUser_Features af ON af.IdAppUser = la.IdAppUser
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc1 ON a.IdCampaign = lc1.IdCampaign
			AND lc1.ListingAlertType = 1
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc2 ON a.IdCampaign = lc2.IdCampaign
			AND lc2.ListingAlertType = 4
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc3 ON a.IdCampaign = lc3.IdCampaign
			AND lc3.ListingAlertType = 8
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc4 ON a.IdCampaign = lc4.IdCampaign
			AND lc4.ListingAlertType = 16
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc5 ON a.IdCampaign = lc5.IdCampaign
			AND lc5.ListingAlertType = 5
		LEFT JOIN ListingAlert_Data_ListingCount_ByListingAlertType lc6 ON a.IdCampaign = lc6.IdCampaign
			AND lc6.ListingAlertType = 12
		WHERE a.IdCampaign IN (
				SELECT IdCampaign
				FROM #Top50Campaign
				)
			AND (
				a.Idwebsite != 561
				OR ISNULL(b.PropertyThumbnail, '') <> ''
				)
			AND la.IdTemplate <> 0
		ORDER BY CASE 
				WHEN la.IdAccountGroup = 605
					THEN a.IdCampaign
				END ASC
			,CASE 
				WHEN la.IdAccountGroup = 605
					THEN b.Price
				END DESC
			,CASE 
				WHEN la.IdAccountGroup = 680
					THEN b.Price
				END DESC
			,CASE 
				WHEN la.IdAccountGroup <> 605
					THEN a.IdCampaign
				END ASC

		SELECT DISTINCT *
		FROM #TEMP
	END
	ELSE
	BEGIN
		SELECT IdAccount
			,IdAccountGroup
			,AddrDisplay AS AddressDisplay
			,Price AS Price
			,ISNULL(PropertyThumbnail,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/templatestudio/placeholder.jpg') AS PropertyThumbnail
			,ContactName
			,ContactEmail
			,CASE WHEN (CONVERT(VARCHAR(10),A.DateCreated,121) >= DATEADD(day,-14, GETDATE())+1)THEN 1 ELSE 0 END AS IsNewPrivateListing
			,1 AS IsAgentAlert
			,257931 AS IdCampaign
			,756 AS IdWebsite
			,'' AS WebsiteUrl
			,'' AS AccountName
			,'' AS IdContact
			,'' AS IdLead
			,'' AS ContactIdAgent
			,'' AS ContactAgentName
			,'' AS ContactAgentEmail
			,'' AS ContactAgentWebsite
			,'' AS IdAgent
			,'' AS Frequency
			,IdPocketListing AS IdListing
			,[Address]
			,AddrCity 
			,AddrStateAbbr
			,'' AS AddressFormatted
			,AddrZip
			,'' AS Photos
			,'' AS NameCountryISO3
			,'' AS OpenHouseDate
			,'' AS OpenHouseTime
			,Bedroom
			,BathsFull
			,BathsPartial
			,'' AS CommentsShort
			,CommentsLong
			,'' AS PostedDaysAgo
			,'' AS CBSAName
			,'' AS AgentPhoto
			,'Washington Fine Properties' AS AgentName
			,'' AS AgentTitle
			,'' AS AgentDesignation
			,'' AS AgentPhoneMobile
			,'' AS AgentPhonePrimary
			,'' AS AgentPhoneOffice
			,'communications@wfp.com' AS AgentEmail
			,'' AS AgentUrl
			,'' AS PropertyWebsiteURL
			,80265 AS IdTemplate
			,'' AS ListingType
			,Latitude
			,Longitude
			,'' AS AgentAddressHTML
			,'' AS SeeMoreLink
			,'' AS ListingAlertType
			,'' AS SeeMoreOpenHousesUrl
			,'' AS SeeMoreNewListingsUrl
			,'' AS SeeMorePriceReducedListingsUrl
			,'' AS SeeMoreInContractListingsUrl
			,'' AS SeeMoreSoldListingsUrl
			,'' AS SeeMoreRentalOpenHousesUrl
			,'' AS SeeMoreSalesOpenHousesUrl
			,'' AS Agent1Name
			,'' AS Agent1Email
			,'' AS Agent1PhoneMobile
			,'' AS Agent1PhoneOffice
			,'' AS Agent2Name
			,'' AS Agent2Email
			,'' AS Agent2PhoneMobile
			,'' AS Agent2PhoneOffice
			,'' AS Agent3Name
			,'' AS Agent3Email
			,'' AS Agent3PhoneMobile
			,'' AS Agent3PhoneOffice
			,'' AS Agent4Name
			,'' AS Agent4Email
			,'' AS Agent4PhoneMobile
			,'' AS Agent4PhoneOffice
			,'' AS IdMLS
			,'' AS Region
			,'' AS EnableListingAlertsEnhancement
			,A.LdpURL AS SeoURL
			,A.ListingStatus
			--,CASE WHEN B.IdListing IS NOT NULL THEN ISNULL(B.DedicatedDomain,b.WebsiteUrl) ELSE   'https://wfp.crm.gabriels.net/PocketListingDetail/'+CAST(IdPocketListing AS VARCHAR)+'-pocket?referer=pocketlistingmanager' END AS SeoURL
		FROM [CRM].dbo.Listing_PocketListing A
		LEFT JOIN [CRM].dbo.Listing_PropertyWebsite B
		ON CAST(A.IdPocketListing AS VARCHAR)=REPLACE(B.idlisting,'-pocket','')
		WHERE IdAccountGroup = 756
		ORDER BY CAST(PRICE AS INT) DESC
	END
END
GO

GRANT EXEC
	ON [dbo].usp_GetListingAlertData
	TO [crm]