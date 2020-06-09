SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetListingAlertData') IS NOT NULL
	DROP PROCEDURE usp_GetListingAlertData
GO

CREATE PROCEDURE [dbo].[usp_GetListingAlertData]
AS
BEGIN
	SET XACT_ABORT ON

	SELECT DISTINCT a.idcampaign
	INTO #Top50Campaign
	FROM Process_ListingAlert a WITH (NOLOCK)
	INNER JOIN ListingAlert_Data b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
	INNER JOIN (
		SELECT DISTINCT TOP 50 c.IdCampaign
		FROM Process_ListingAlert c WITH (NOLOCK)
		INNER JOIN ListingAlert_Data d WITH (NOLOCK) ON c.IdCampaign = d.IdCampaign
		WHERE c.IsProcessed = 0
		ORDER BY c.IdCampaign
		) RS ON a.IdCampaign = rs.IdCampaign

	UPDATE Process_ListingAlert
	SET IsProcessed = 2
	WHERE IdCampaign IN (
			SELECT idcampaign
			FROM #Top50Campaign
			)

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
		,a.contactAgentWebsite
		,a.CampaignCreatedby
		,a.Frequency
		,b.IdListing
		,b.Address
		,b.AddrCity
		,b.AddrStateAbbr
		,b.AddressFormatted
		,b.AddrZip
		,b.PropertyThumbnail
		,b.Photos
		,b.NameCountryISO3
		,b.OpenHouseDate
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
				THEN 'Marketing'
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
				THEN 'Marketing@HamptonsRE.com'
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
				THEN 'https://www.hamptonsre.com/sales/the-hamptons-ny-area/all-open-house'
			ELSE ''
			END AS 'SeeMoreLink'
		,b.AddressDisplay
		,b.ListingAlertType
		,CASE 
			WHEN la.IdAccountGroup = 605
				THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/not-in-contract-alt/all-open-house'
			ELSE ''
			END AS 'SeeMoreOpenHousesUrl'
		,CASE 
			WHEN la.IdAccountGroup = 605
				THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/not-in-contract-alt/week-posted'
			ELSE ''
			END AS 'SeeMoreNewListingsUrl'
		,CASE 
			WHEN la.IdAccountGroup = 605
				THEN 'https://www.hamptonsre.com/sales/the-hamptons-and-north-fork-ny-area/not-in-contract-alt/reduction-alt'
			ELSE ''
			END AS 'SeeMorePriceReducedListingsUrl'
		,b.AgentPhoneBroker
	FROM Process_ListingAlert a WITH (NOLOCK)
	INNER JOIN ListingAlert_Data b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
	INNER JOIN ListingAlerts la WITH (NOLOCK) ON a.IdCampaign = la.IdCampaign
	INNER JOIN [172.20.21.21].CRM.dbo.Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdCampaign IN (
			SELECT IdCampaign
			FROM #Top50Campaign
			) --- Or a.IdCampaign=30391    	
		AND (
			a.Idwebsite != 561
			OR ISNULL(b.PropertyThumbnail, '') <> ''
			)
	ORDER BY a.IdCampaign
END

GRANT EXEC
	ON [dbo].usp_GetListingAlertData
	TO [crm]